using UnityEngine;

public enum LevelGoal
{
    CollectCoins,
    ReachExit,
    DefeatEnemies,
    DefeatBoss
}

[System.Serializable]
public class EnemySpawn
{
    public GameObject enemyPrefab;
    public Vector3 spawnPosition;
}

[CreateAssetMenu(
    fileName = "Level_01",
    menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Level")]
    public int levelNumber = 1;
    public string levelName = "Level 1";
    public LevelGoal goal = LevelGoal.CollectCoins;

    [Header("Layout")]
    public GameObject layoutPrefab;
    public Vector3 playerSpawnPosition;
    public Vector3 exitPosition;
    public Vector3 cameraPosition;

    [Header("Coins")]
    public GameObject coinPrefab;
    public Vector3[] coinPositions;
    public int coinsRequired = 6;

    [Header("Enemies")]
    public EnemySpawn[] enemies;

    public GameObject bossPrefab;
    public Vector3 bossSpawnPosition;
    public GameObject bossHealthBarPrefab;

    [Header("Rules")]
    public float killY = 204.678f;   // player dies and the level restarts below this height

    [Header("Time")]
    public float timeLimit = 120f;
    public float threeStarGoal = 30f;
    public float twoStarGoal = 60f;

    public int GetStars(float timeUsed)
    {
        if (timeUsed <= threeStarGoal)
            return 3;

        if (timeUsed <= twoStarGoal)
            return 2;

        return 1;
    }
}
