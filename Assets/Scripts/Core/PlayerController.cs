using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;


[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Data y Referencias")]
    public SO_CharacterStats Stats; // ScriptableObject con los datos de velocidad y combos
    public CharacterController controller;
    public Animator animator;

    // Variables públicas ocultas para que los Estados puedan acceder a ellas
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
    private IState currentState; // Referencia a la interfaz del estado actual [2]
    //Fallbacks o llamados de vuelta
    public Vector3 LastMovementDirection { get; private set; }

    //Direccion que da el mouse para hacer el ataque
    public Vector3 GetActionDirection()
    {
        if (actionDirection.sqrMagnitude > 0.01f)
            return actionDirection;

        if (lastMoveDirection.sqrMagnitude > 0.01f)
            return lastMoveDirection;

        return transform.forward;
    }

    //Direccion que da el mouse para hacer el ataque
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

        // En lugar de ejecutar la acción, GUARDAMOS el botón en el búfer
        inputs.Player.Attack.performed += ctx => Buffer.AddInput("Attack");
        inputs.Player.Dodge.performed += ctx => Buffer.AddInput("Dodge");
        inputs.Player.Ability1.performed += ctx => Buffer.AddInput("Ability1");
        inputs.Player.Ability2.performed += ctx => Buffer.AddInput("Ability2");
    }

    private void OnEnable() => inputs.Enable();
    private void OnDisable() => inputs.Disable();

    private void Start()
    {
        // El jugador comienza en el estado de movimiento
        ChangeState(new MoveState(this));
    }
    void UpdateActionDirection()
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
        // 1. Manejar el reseteo del combo si pasa mucho tiempo sin atacar
        if (comboIndex > 0 && Time.time > lastAttackTime + Stats.basicCombo[comboIndex - 1].comboWindow)
        {
            comboIndex = 0;
        }

        // 2. Ejecutar la lógica del estado actual en cada frame [5]
        currentState?.Execute();
    }

    public void UpdateAnimatorSpeed()
    {
        float speed = controller.velocity.magnitude;
        animator.SetFloat("Speed", speed);
    }

    // Método para transicionar entre estados [2]
    public void ChangeState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }
}