using UnityEngine;

public class Bomb : Hazard
{
    public Animator animator;
    [SerializeField] float fuseTime = 2f;
    [SerializeField] int bombDamage = 2;
    void Start()
    {
        Invoke(nameof(Explode), fuseTime);   // один отложенный вызов
    }

    void Explode()
    {
        animator.SetBool("isExploded", true);
        Destroy(gameObject, 1f);
    }

    protected override void OnHitPlayer(Health p) { p.TakeDamage(bombDamage); }
}