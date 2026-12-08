using UnityEngine;

public class Boss : MonoBehaviour
{
    public static bool Defeated;

    public BossStats bossStats;

    public int hp;
    public BossHealthBar bar;
    public Animator exitAnimator;
    public Animator animator;

    private int maxHp;
    private bool dead;

    void Awake()
    {
        Defeated = false;
        if (!bossStats) { Debug.LogError("Boss: assign BossStats.", this); maxHp = 1; return; }
        maxHp = bossStats.maxHp;
    }

    public void Setup(BossHealthBar healthBar, Animator exit)
    {
        if (healthBar)
        {
            bar = healthBar;
            bar.gameObject.SetActive(true);
        }
        if (exit) exitAnimator = exit;
    }

    void Start()
    {
        hp = maxHp;
        if (bar) bar.SetValue(1f);
        Debug.Log("Boss HP: " + hp);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(bossStats ? bossStats.bulletDamage : 1);
            Destroy(other.gameObject);
        }
    }

    public void TakeDamage(int dmg)
    {
        hp = Mathf.Max(hp - dmg, 0);
        if (bar) bar.SetValue((float)hp / maxHp);
        JuiceManager.EnemyHit(transform.position);
        var flash = GetComponent<HitFlash>();
        if (flash) flash.Flash();

        if (hp <= 0) Die();
    }

    void Die()
    {
        if (dead) return;
        dead = true;
        Defeated = true;

        JuiceManager.Death(transform.position);
        MusicManager.Instance.PlayDeath();
        if (animator) animator.SetBool("IsDead", true);
        if (exitAnimator)
        {
            exitAnimator.SetBool("bossDead", true);
            exitAnimator.SetBool("coinCollected", true);
        }
        if (bar) bar.gameObject.SetActive(false);
        Destroy(gameObject, 1f);
    }
}
