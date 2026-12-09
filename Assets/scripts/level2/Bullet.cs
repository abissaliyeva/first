using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float lifetime = 3f;
    Rigidbody2D rb;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void OnEnable()
    {
        rb.linearVelocity = transform.right * speed;
        CancelInvoke();
        Invoke(nameof(Despawn), lifetime);
    }

    void OnDisable() { CancelInvoke(); }

    void Despawn() { Pools.Despawn(gameObject); }
}