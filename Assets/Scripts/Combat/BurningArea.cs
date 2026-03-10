using UnityEngine;

public class BurningArea : MonoBehaviour
{
    [Header("Lifetime")]
    public float duration = 2f;

    [Header("Damage")]
    public LayerMask enemyLayers = ~0;
    public float radius = 2.5f;
    public float tickInterval = 0.25f;
    public float damagePerTick = 10f;

    private float endsAt;
    private float tickTimer;

    private void OnEnable()
    {
        endsAt = Time.time + duration;
    }

    private void Update()
    {
        if (Time.time >= endsAt)
        {
            Destroy(gameObject);
            return;
        }

        tickTimer += Time.deltaTime;
        if (tickTimer >= tickInterval)
        {
            tickTimer = 0f;
            DoTick();
        }
    }

    private void DoTick()
    {
        Collider[] cols = Physics.OverlapSphere(transform.position, radius, enemyLayers, QueryTriggerInteraction.Collide);
        if (cols == null) return;

        for (int i = 0; i < cols.Length; i++)
        {
            Collider c = cols[i];
            if (c == null) continue;

            GameObject target = c.attachedRigidbody != null ? c.attachedRigidbody.gameObject : c.gameObject;
            if (target == null) continue;

            target.SendMessageUpwards("TakeDamage", damagePerTick, SendMessageOptions.DontRequireReceiver);
        }
    }
}
