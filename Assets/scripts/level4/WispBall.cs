using UnityEngine;

public class WispBall : MonoBehaviour
{
    public WispStats wispStats;
    private float lifetime;
    [SerializeField] GameObject impactEffect;

    int damage;
    LayerMask obstacleMask;

    public void Init(Vector2 direction, float speed, int dmg, LayerMask obstacles)
    {
        lifetime = wispStats.lifetime;
        damage = dmg;
        obstacleMask = obstacles;
        var rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.linearVelocity = direction.normalized * speed;
        CancelInvoke();
        Invoke(nameof(Despawn), lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<Health>() is Health target)
        {
            target.TakeDamage(damage);
            Remove();
        }
        else if (((1 << other.gameObject.layer) & obstacleMask) != 0)
        {
            Remove();
        }
    }

    void Remove()
    {
        if (impactEffect) Instantiate(impactEffect, transform.position, Quaternion.identity);
        JuiceManager.Spark(transform.position, new Color(0.5f, 0.9f, 1f));
        Destroy(gameObject);
    }

    void OnDisable() { CancelInvoke(); }
    void Despawn() { Pools.Despawn(gameObject); }
}
