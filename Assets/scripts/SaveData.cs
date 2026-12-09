
using System;
using System.Collections.Generic;

[Serializable]
public class LevelResult
{
    public int levelNumber;
    public int bestStars;
    public float bestTime;
    public int bestScore;
}

[Serializable]
public class SaveData
{
    public int version = 1;
    public int unlockedLevel = 1;
    public float musicVolume = 1f;
    public float sfxVolume = 1f;
    public string language = "";

    public List<LevelResult> results = new();
}
