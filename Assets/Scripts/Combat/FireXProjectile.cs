using UnityEngine;

public class FireXProjectile : MonoBehaviour
{
    [Header("Motion")]
    public float speed = 12f;
    public float lifetime = 2f;

    [Header("Damage")]
    public LayerMask enemyLayers = ~0;
    public float damage = 25f;
    public float tickInterval = 0.1f;

    [Tooltip("Size of each diagonal slash box.")]
    public Vector3 boxSize = new Vector3(1.6f, 2f, 3.2f);

    [Tooltip("Forward offset from the projectile position used for the overlap.")]
    public float forwardOffset = 0.6f;

    private float tickTimer;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += transform.forward * (speed * Time.deltaTime);

        tickTimer += Time.deltaTime;
        if (tickTimer >= tickInterval)
        {
            tickTimer = 0f;
            DoXDamage();
        }
    }

    private void DoXDamage()
    {
        Vector3 center = transform.position + transform.forward * forwardOffset;
        Vector3 half = boxSize * 0.5f;

        Quaternion rotA = transform.rotation * Quaternion.Euler(0f, 45f, 0f);
        Quaternion rotB = transform.rotation * Quaternion.Euler(0f, -45f, 0f);

        ApplyBox(center, half, rotA);
        ApplyBox(center, half, rotB);
    }

    private void ApplyBox(Vector3 center, Vector3 halfExtents, Quaternion rotation)
    {
        Collider[] cols = Physics.OverlapBox(center, halfExtents, rotation, enemyLayers, QueryTriggerInteraction.Collide);
        if (cols == null) return;

        for (int i = 0; i < cols.Length; i++)
        {
            Collider c = cols[i];
            if (c == null) continue;

            GameObject target = c.attachedRigidbody != null ? c.attachedRigidbody.gameObject : c.gameObject;
            if (target == null) continue;

            target.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        }
    }
}
