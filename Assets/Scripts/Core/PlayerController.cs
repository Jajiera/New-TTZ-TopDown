using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Data y Referencias")]
    public SO_CharacterStats Stats;
    public CharacterController controller;
    public Animator animator;

    [Header("Combat")]
    [Tooltip("Layers considered valid targets for ability/attack hits.")]
    public LayerMask enemyLayers = ~0;

    [Tooltip("Vertical offset added to the hitbox center so Overlap queries are around chest height.")]
    public float hitboxCenterYOffset = 1f;

    [Header("Melting")]
    public float meltingDuration = 8f;

    [Tooltip("Cooldown multiplier applied while Melting (e.g. 0.7 = 30% less CD).")]
    [Range(0.05f, 1f)]
    public float meltingCooldownMultiplier = 0.7f;

    // Variables publicas ocultas para que los Estados puedan acceder a ellas
    [HideInInspector] public Vector2 moveInput;
    [HideInInspector] public Vector2 lookInput;
    [HideInInspector] public int comboIndex = 0;
    [HideInInspector] public float lastAttackTime = 0f;
    [HideInInspector] public Vector3 actionDirection;
    [HideInInspector] public Vector3 lastMoveDirection = Vector3.forward;
    [HideInInspector] public Vector3 currentVelocity;

    // Sistemas internos
    public InputBuffer Buffer { get; private set; }
    private InputSystem_Actions inputs;
    private IState currentState;

    private readonly float[] abilityCooldownEnds = new float[4];
    private float meltingEndsAt;

    public bool IsMelting => Time.time < meltingEndsAt;

    // Direccion que da el mouse para hacer el ataque
    public Vector3 GetActionDirection()
    {
        if (actionDirection.sqrMagnitude > 0.01f)
            return actionDirection;

        if (lastMoveDirection.sqrMagnitude > 0.01f)
            return lastMoveDirection;

        return transform.forward;
    }

    public Vector3 GetMoveInputDirection()
    {
        Vector3 inputDir = new Vector3(moveInput.x, 0f, moveInput.y);

        if (inputDir.sqrMagnitude > 0.01f)
        {
            return inputDir.normalized;
        }
        if (lookInput.sqrMagnitude > 0.01f)
            return lookInput;

        return transform.forward;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        Buffer = new InputBuffer();
        inputs = new InputSystem_Actions();

        // Mapeo continuo de direcciones
        inputs.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputs.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        inputs.Player.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        inputs.Player.Look.canceled += ctx => lookInput = Vector2.zero;

        // En lugar de ejecutar la accion, GUARDAMOS el boton en el buffer
        inputs.Player.Attack.performed += ctx => Buffer.AddInput("Attack");
        inputs.Player.Dodge.performed += ctx => Buffer.AddInput("Dodge");
        inputs.Player.Ability1.performed += ctx => Buffer.AddInput("Ability1");
        inputs.Player.Ability2.performed += ctx => Buffer.AddInput("Ability2");
        // Nota: si mas adelante agregas InputActions para Ability3/Ultimate,
        // solo necesitas encolar aqui: Buffer.AddInput("Ability3") / Buffer.AddInput("Ultimate").
    }

    private void OnEnable() => inputs.Enable();
    private void OnDisable() => inputs.Disable();

    private void Start()
    {
        ChangeState(new MoveState(this));
    }

    private void UpdateActionDirection()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 playerScreenPos = Camera.main.WorldToScreenPoint(transform.position);

        Vector2 lookDir = mouseScreenPos - playerScreenPos;

        if (lookDir.sqrMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(lookDir.x, lookDir.y) * Mathf.Rad2Deg;
            actionDirection = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
        }
    }

    private void Update()
    {
        UpdateActionDirection();

        // Reseteo del combo si pasa mucho tiempo sin atacar
        if (comboIndex > 0 && Time.time > lastAttackTime + Stats.basicCombo[comboIndex - 1].comboWindow)
        {
            comboIndex = 0;
        }

        currentState?.Execute();
    }

    public void ChangeState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    public bool CanUseAbilitySlot(AbilitySlot slot)
    {
        int i = (int)slot;
        if (i < 0 || i >= abilityCooldownEnds.Length) return true;
        return Time.time >= abilityCooldownEnds[i];
    }

    public void StartAbilityCooldown(AbilitySlot slot, float baseCooldownSeconds)
    {
        int i = (int)slot;
        if (i < 0 || i >= abilityCooldownEnds.Length) return;

        float cd = Mathf.Max(0f, baseCooldownSeconds);
        if (cd <= 0f) return;

        if (IsMelting)
            cd *= Mathf.Clamp(meltingCooldownMultiplier, 0.05f, 1f);

        abilityCooldownEnds[i] = Time.time + cd;
    }

    public void RefreshMelting()
    {
        meltingEndsAt = Time.time + Mathf.Max(0.01f, meltingDuration);
    }

    public bool TryStartAbilitySlot(AbilitySlot slot)
    {
        if (!CanUseAbilitySlot(slot))
            return false;

        int idx = (int)slot;
        if (Stats == null || Stats.specialAbilities == null || Stats.specialAbilities.Length <= idx)
            return false;

        SO_Ability ability = Stats.specialAbilities[idx];
        if (ability == null)
            return false;

        ChangeState(new AbilityState(this, ability));
        return true;
    }

    public void ApplyAbilityHit(SO_Ability ability, AbilityHit hit, Vector3 direction)
    {
        if (ability == null) return;

        float dmgMult = hit.damageMultiplier;
        if (dmgMult <= 0f) dmgMult = 1f;

        Vector3 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : transform.forward;
        Quaternion rot = Quaternion.LookRotation(dir);

        Vector3 baseCenter = controller != null ? controller.bounds.center : transform.position;
        baseCenter += Vector3.up * hitboxCenterYOffset;

        Vector3 center = baseCenter + dir * hit.forwardOffset;

        Collider[] cols;
        if (hit.shape == AbilityHitShape.Sphere)
        {
            float r = Mathf.Max(0.01f, hit.radius);
            cols = Physics.OverlapSphere(center, r, enemyLayers, QueryTriggerInteraction.Collide);
        }
        else
        {
            Vector3 half = hit.boxSize;
            if (half.sqrMagnitude < 0.0001f)
                half = new Vector3(2f, 2f, 2f);
            half *= 0.5f;

            cols = Physics.OverlapBox(center, half, rot, enemyLayers, QueryTriggerInteraction.Collide);
        }

        if (cols == null || cols.Length == 0) return;

        for (int i = 0; i < cols.Length; i++)
        {
            Collider c = cols[i];
            if (c == null) continue;

            GameObject target = c.attachedRigidbody != null ? c.attachedRigidbody.gameObject : c.gameObject;
            if (target == null) continue;

            float finalDamage = ability.damage * dmgMult;

            // Bonus vs launched
            if (hit.extraDamageVsLaunchedMultiplier > 1.001f)
            {
                LaunchedStatus launched = target.GetComponentInParent<LaunchedStatus>();
                if (launched != null && launched.IsLaunched)
                {
                    finalDamage *= hit.extraDamageVsLaunchedMultiplier;
                }
            }

            target.SendMessageUpwards("TakeDamage", finalDamage, SendMessageOptions.DontRequireReceiver);

            if (hit.markLaunched && hit.launchedDuration > 0f)
            {
                target.SendMessageUpwards("MarkLaunched", hit.launchedDuration, SendMessageOptions.DontRequireReceiver);
            }

            if (hit.dotTotalDamage > 0f && hit.dotDuration > 0f)
            {
                int ticks = hit.dotTicks <= 0 ? 10 : hit.dotTicks;
                StartCoroutine(ApplyDotRoutine(target, hit.dotTotalDamage, hit.dotDuration, ticks));
            }
        }
    }

    private IEnumerator ApplyDotRoutine(GameObject target, float totalDamage, float duration, int ticks)
    {
        if (target == null) yield break;

        ticks = Mathf.Max(1, ticks);
        float tickDamage = totalDamage / ticks;
        float dt = duration / ticks;

        for (int i = 0; i < ticks; i++)
        {
            if (target == null) yield break;
            target.SendMessageUpwards("TakeDamage", tickDamage, SendMessageOptions.DontRequireReceiver);
            yield return new WaitForSeconds(dt);
        }
    }

    public void SpawnMeltingExtraIfAny(SO_Ability ability)
    {
        if (!IsMelting) return;
        if (ability == null) return;
        if (ability.meltingExtraPrefab == null) return;

        Vector3 spawnPos = transform.TransformPoint(ability.meltingExtraLocalOffset);
        Quaternion spawnRot = transform.rotation;
        GameObject go = Instantiate(ability.meltingExtraPrefab, spawnPos, spawnRot);

        if (ability.meltingExtraLifetime > 0f)
            Destroy(go, ability.meltingExtraLifetime);
    }
}
