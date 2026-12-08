using UnityEngine;

public static class GameSession
{
    public static int levelIndex = 0;
}

public class LevelLoader : MonoBehaviour
{
    [Header("Levels")]
    [SerializeField] private LevelData[] levels;


    [Header("Scene Objects")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform exitDoor;

    public static LevelData CurrentLevel { get; private set; }
    public static int LevelCount { get; private set; }

    
    private void Awake()
    {
        if (levels == null || levels.Length == 0)
        {
            Debug.LogError("No LevelData assets assigned!");
            return;
        }

        LevelCount = levels.Length;

        int index = GameSession.levelIndex;

        Debug.Log("Selected level index: " + index);

        if (index < 0 || index >= levels.Length)
        {
            Debug.LogError("Invalid level index: " + index);
            return;
        }

        CurrentLevel = levels[index];

        if (CurrentLevel == null)
        {
            Debug.LogError("LevelData is missing at index " + index);
            return;
        }

        Debug.Log("Loading LevelData: " + CurrentLevel.levelName);

        LoadLevel(CurrentLevel);
    }


    private void LoadLevel(LevelData data)
    {
        Debug.Log("Loading " + data.levelName);
        Boss.Defeated = false;

        GameObject layout = null;
        if (data.layoutPrefab != null)
        {
            layout = Instantiate(data.layoutPrefab);
            SetupBackgrounds(layout);
        }

        if (player != null)
        {
            player.position = data.playerSpawnPosition;
        }

        if (exitDoor != null)
        {
            exitDoor.position = data.exitPosition;
        }
        PlaceCamera(data);

        if (data.coinPrefab != null &&
            data.coinPositions != null)
        {
            foreach (Vector3 position in data.coinPositions)
            {
                Instantiate(
                    data.coinPrefab,
                    position,
                    Quaternion.identity
                );
            }
        }

        if (data.enemies != null)
        {
            foreach (EnemySpawn enemy in data.enemies)
            {
                if (enemy == null ||
                    enemy.enemyPrefab == null)
                    continue;

                Instantiate(
                    enemy.enemyPrefab,
                    enemy.spawnPosition,
                    Quaternion.identity
                );
            }
        }

        if (data.goal == LevelGoal.DefeatBoss)
        {
            SetupBoss(data, layout);
        }

        if (data.goal == LevelGoal.CollectCoins &&
            data.coinPositions != null &&
            data.coinsRequired != data.coinPositions.Length)
        {
            Debug.LogWarning(
                "Required coins differ from spawned coins!"
            );
        }

        Debug.Log("Level loaded successfully!");
    }

    private void SetupBoss(LevelData data, GameObject layout)
    {
        Boss boss = layout != null ? layout.GetComponentInChildren<Boss>(true) : null;

        if (boss == null && data.bossPrefab != null)
        {
            GameObject spawned = Instantiate(
                data.bossPrefab,
                data.bossSpawnPosition,
                Quaternion.identity
            );
            boss = spawned.GetComponent<Boss>();
        }
        else if (boss != null && data.bossSpawnPosition != Vector3.zero)
        {
            boss.transform.position = data.bossSpawnPosition;
        }

        if (boss == null)
        {
            Debug.LogError(
                "Goal is DefeatBoss but no Boss was found. Put a Boss in the layout prefab " +
                "or assign Boss Prefab in " + data.name
            );
            return;
        }

        BossHealthBar bar = FindFirstObjectByType<BossHealthBar>(FindObjectsInactive.Include);

        if (bar == null && data.bossHealthBarPrefab != null)
        {
            Canvas canvas = FindRootCanvas();
            if (canvas != null)
            {
                bar = Instantiate(data.bossHealthBarPrefab, canvas.transform, false)
                    .GetComponent<BossHealthBar>();
            }
        }

        if (bar == null)
        {
            Debug.LogWarning("No boss health bar. Assign Boss Health Bar Prefab in " + data.name);
        }

        Animator exitAnimator = exitDoor != null ? exitDoor.GetComponent<Animator>() : null;

        boss.Setup(bar, exitAnimator);
    }

    private static Canvas FindRootCanvas()
    {
        foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (c.isRootCanvas) return c;
        }
        return null;
    }

    private static void SetupBackgrounds(GameObject layout)
    {
        foreach (SpriteRenderer sr in layout.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr.gameObject.name != "bg") continue;

            sr.sortingOrder = -100;
            if (sr.GetComponent<BackgroundFill>() == null)
                sr.gameObject.AddComponent<BackgroundFill>();
        }
    }

    private void PlaceCamera(LevelData data)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("No camera with the MainCamera tag found!");
            return;
        }

        if (data.cameraPosition != Vector3.zero)
        {
            Vector3 p = cam.transform.position;
            cam.transform.position = new Vector3(data.cameraPosition.x, data.cameraPosition.y, p.z);
        }

        CameraFit fit = cam.GetComponent<CameraFit>();
        if (fit == null) fit = cam.gameObject.AddComponent<CameraFit>();
        fit.Fit();
    }
}