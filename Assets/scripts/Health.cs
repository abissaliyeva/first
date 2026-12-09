using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{
    public PlayerStats playerStats;
    public TextMeshProUGUI healthText;

    [Header("Game over / revive")]
    public GameObject gameOverPanel;
    public Button reviveButton;

    private int hp;
    bool invincible;
    bool dead;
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
        if (gameOverPanel) gameOverPanel.SetActive(false);
        UpdateText();
    }

    void UpdateText() { healthText.text = Loc.T("health") + ": " + hp; }
    void OnEnable()  { Loc.Changed += UpdateText; }
    void OnDisable() { Loc.Changed -= UpdateText; }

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
        if (invincible || dead) return;
        hp -= dmg;
        UpdateText();
        MusicManager.Instance.PlayHit();

        if (hp <= 0)
        {
            dead = true;
            JuiceManager.Death(transform.position);
            StartCoroutine(ShowGameOver());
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
        UpdateText();
        MusicManager.Instance.PlayHeal();
        JuiceManager.Pickup(transform.position, new Color(0.3f, 1f, 0.4f));
    }

    IEnumerator ShowGameOver()
    {
        MusicManager.Instance.PlayLose();
        yield return new WaitForSecondsRealtime(playerStats.deathRestartDelay);

        if (!gameOverPanel)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            yield break;
        }
        gameOverPanel.SetActive(true);
        if (reviveButton)
            reviveButton.interactable = AdsManager.Instance != null && AdsManager.Instance.IsRewardedReady;
        Time.timeScale = 0f;
    }

    public void OnReviveClicked()
    {
        if (AdsManager.Instance == null) return;
        AdsManager.Instance.ShowRewarded(
            onReward: Revive, 
            onNotAvailable: () => { if (reviveButton) reviveButton.interactable = false; });
    }

    void Revive()
    {
        dead = false;
        hp = 1;
        UpdateText();
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
        sr.enabled = true;
        StartCoroutine(Invincibility());
    }
}