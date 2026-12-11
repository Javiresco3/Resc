using UnityEngine;

public static class LevelProgress
{
    private const string UnlockedLevelKey = "HighestUnlockedLevel";
    private const int DefaultUnlockedLevel = 1;

    public static int GetHighestUnlockedLevel()
    {
        return Mathf.Max(DefaultUnlockedLevel, PlayerPrefs.GetInt(UnlockedLevelKey, DefaultUnlockedLevel));
    }

    public static bool IsLevelUnlocked(int levelNumber)
    {
        return levelNumber <= GetHighestUnlockedLevel();
    }

    public static void UnlockUpToLevel(int levelNumber)
    {
        int currentHighest = GetHighestUnlockedLevel();
        if (levelNumber > currentHighest)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, levelNumber);
            PlayerPrefs.Save();
        }
    }

    public static void UnlockAllLevels(int totalLevels = 3)
    {
        PlayerPrefs.SetInt(UnlockedLevelKey, Mathf.Max(DefaultUnlockedLevel, totalLevels));
        PlayerPrefs.Save();
    }

    public static void ResetProgress()
    {
        PlayerPrefs.SetInt(UnlockedLevelKey, DefaultUnlockedLevel);
        PlayerPrefs.Save();
    }
}