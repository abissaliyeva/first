using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player2D : MonoBehaviour
{
    public PlayerStats playerStats;  
    public GameObject winPanel;           
    public TextMeshProUGUI messageText;    
    public TextMeshProUGUI coinsText;    
    public bool coinCollected = false;  

    private Rigidbody2D rb;

    public Animator animator;
    public Animator portalAnimator;
    public GameObject settingsPanel;

    private float speed;

    private bool onGround;
    private bool levelCompleted = false;
    private bool bossUiUpdated = false;
    private bool isJumping = false;
    private bool isFalling = false;


    SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        speed = playerStats.speed;
    }


    private int coins;
    private int coinsTotal;

    void Start()
    {
        Time.timeScale = 1f;

        if (winPanel != null) winPanel.SetActive(false);
        if (messageText != null) messageText.gameObject.SetActive(false);

        coinsTotal = GameObject.FindGameObjectsWithTag("Coin").Length;
        LevelData level = LevelLoader.CurrentLevel; 
        if (coinsTotal == 0 && level != null && level.goal == LevelGoal.CollectCoins)
            coinsTotal = level.coinsRequired;
        Debug.Log("Total coins needed: " + coinsTotal);

        StartCoroutine(ShowMessage(IsBossLevel
            ? Loc.T("boss_open")
            : Loc.T("collect_win") + " " + coins + " / " + coinsTotal));

        UpdateUI();
    }

    void Update()
    {
        if (IsBossLevel && Boss.Defeated && !bossUiUpdated)
        {
            bossUiUpdated = true;
            UpdateUI();
        }

        LevelData level = LevelLoader.CurrentLevel;
        if (level != null && !isFalling && transform.position.y < level.killY)
        {
            StartCoroutine(DieAndRestart());
        }
    }

    private IEnumerator DieAndRestart()
    {
        isFalling = true;
        MusicManager.Instance.PlayLose();
        yield return new WaitForSecondsRealtime(playerStats.deathRestartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground")){
            onGround = true;
            animator.SetBool("IsJump", false);
        }
        if (other.gameObject.CompareTag("Enemy"))
            gameObject.GetComponent<Health>().TakeDamage(1);
    }


    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            JuiceManager.Pickup(other.transform.position, new Color(1f, 0.85f, 0.2f));
            Destroy(other.gameObject);
            coins++;
            MusicManager.Instance.PlayPickup();
            coinsText.text = Loc.T("coins") + ": " + coins + " / " + coinsTotal;
            if (coinsTotal > 0 && coins >= coinsTotal)
            {
                coinCollected = true;
                portalAnimator.SetBool("coinCollected", true);
            }
            UpdateUI();
        }

        
        if (other.CompareTag("Exit"))
        {
            if (GoalReached() && !levelCompleted)
            {
                LevelData level = LevelLoader.CurrentLevel;

                if (level == null)
                {
                    Debug.LogError("LevelData is missing!");
                    return;
                }

                if (SaveManager.Instance == null)
                {
                    Debug.LogError("SaveManager is missing!");
                    return;
                }
                MusicManager.Instance.PlayWin();
                JuiceManager.Win(other.transform.position);
                levelCompleted = true;

                float elapsedTime = Time.timeSinceLevelLoad;

                int earnedStars = level.GetStars(elapsedTime);

                SaveManager.Instance.CompleteLevel(
                    level.levelNumber,
                    earnedStars,
                    elapsedTime
                );

                Debug.Log(
                    "Level " + level.levelNumber +
                    " completed! Stars: " + earnedStars
                );

                Debug.Log(
                    "Unlocked Level: " +
                    SaveManager.Instance.Data.unlockedLevel
                );

                winPanel.SetActive(true);
                Time.timeScale = 0f;
            }
            else if (!levelCompleted)
            {
                StopAllCoroutines();

                StartCoroutine(ShowMessage(
                    IsBossLevel
                        ? Loc.T("boss_first")
                        : Loc.T("collect_more") + " " + coins + " / " + coinsTotal
                ));
            }
        }


        
        if (other.CompareTag("BulletBoss"))
        {
            gameObject.GetComponent<Health>().TakeDamage(1);
        }
    }

    bool IsBossLevel =>
        LevelLoader.CurrentLevel != null &&
        LevelLoader.CurrentLevel.goal == LevelGoal.DefeatBoss;

    bool GoalReached()
    {
        return IsBossLevel ? Boss.Defeated : coins >= coinsTotal;
    }

    void UpdateUI()
    {
        if (coinsText == null) return;

        coinsText.text = Loc.T("coins") + " " + coins + " / " + coinsTotal;
    }

    IEnumerator ShowMessage(string text)
    {
        messageText.text = text;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(playerStats.messageSeconds);
        messageText.gameObject.SetActive(false);
    }




    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    
    
    
    public void nextLevel()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager missing!");
            return;
        }

        if (LevelLoader.CurrentLevel == null)
        {
            Debug.LogError("Current LevelData missing!");
            return;
        }

        int currentIndex = GameSession.levelIndex;
        int nextIndex = currentIndex + 1;

        Debug.Log("Current Level: " + (currentIndex + 1));
        Debug.Log("Next Level: " + (nextIndex + 1));
        Debug.Log("Total Levels: " + LevelLoader.LevelCount);
        Debug.Log("Unlocked Level: " +
            SaveManager.Instance.Data.unlockedLevel);

        if (nextIndex >= LevelLoader.LevelCount)
        {
            Debug.Log("All levels completed!");
            return;
        }

        if (!SaveManager.Instance.IsLevelUnlocked(nextIndex + 1))
        {
            Debug.LogWarning("Next level is locked!");
            return;
        }

        GameSession.levelIndex = nextIndex;

        string scene = SceneManager.GetActiveScene().name;
        System.Action load = () =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene);
        };

        if (AdsManager.Instance != null) AdsManager.Instance.ShowInterstitial(load);
        else load();
    }

    void OnEnable()  { Loc.Changed += UpdateUI; }
    void OnDisable() { Loc.Changed -= UpdateUI; }




    public void backToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void clickSettings()
    {
        Time.timeScale = 0f;
        if (MusicManager.Instance != null) MusicManager.Instance.SetPaused(true); 
        settingsPanel.SetActive(true);
    }

    public void closeSettings()
    {
        Time.timeScale = 1f;
        if (MusicManager.Instance != null) MusicManager.Instance.SetPaused(false);
        settingsPanel.SetActive(false);
    }

    
}