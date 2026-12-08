using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Health : MonoBehaviour
{
    public PlayerStats playerStats;
    
    public TextMeshProUGUI healthText; 
    private int hp;

    bool invincible;
    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (!playerStats)
        {
            var p2d = GetComponent<Player2D>();
            if (p2d) playerStats = p2d.playerStats;
        }
        if (!playerStats)
            Debug.LogError("Health: assign PlayerStats.", this);
        hp = playerStats ? playerStats.hp : 1;
        healthText.text = "Health: " + hp;
    }

    IEnumerator Invincibility()
    {
        invincible = true;
        for (int i = 0; i < playerStats.invincibleBlinks; i++)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(playerStats.blinkInterval);
        }
        sr.enabled = true;
        invincible = false;
    }

    public void TakeDamage(int dmg)
    {
        if (invincible) return;
        hp -= dmg;
        healthText.text = "Health: " + hp;
        MusicManager.Instance.PlayHit();

        if (hp <= 0)
        {
            JuiceManager.Death(transform.position);
            StartCoroutine(DieAndRestart());
            return;             
        }

        JuiceManager.Hit(transform.position);
        var flash = GetComponent<HitFlash>();
        if (flash) flash.Flash();

        StartCoroutine(Invincibility());
    }

    public void Heal(int amount)
    {
        hp += amount;
        healthText.text = "Health: " + hp;
        MusicManager.Instance.PlayHeal();
        JuiceManager.Pickup(transform.position, new Color(0.3f, 1f, 0.4f));
    }

    void GameOver()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Debug.Log("Game Over");
    }

    private IEnumerator DieAndRestart()
    {
        MusicManager.Instance.PlayLose();
        yield return new WaitForSecondsRealtime(playerStats.deathRestartDelay);
        GameOver();
    }
}