using UnityEngine;

// Saves the player's progress: which levels are unlocked and the best herb count in each one.
// PlayerPrefs keeps the numbers even after the game is closed (it also works in the browser).
public static class SaveData
{
    // the levels in order. These names must match the scene names.
    public static readonly string[] LevelScenes = { "SampleScene", "Level2", "Level3" };

    const string UnlockedKey = "levelsUnlocked";
    const string HerbsKey = "bestHerbs"; // + the level number

    // level 0 is the first level. It is always unlocked.
    public static bool IsUnlocked(int level)
    {
        return level < PlayerPrefs.GetInt(UnlockedKey, 1);
    }

    public static int GetBestHerbs(int level)
    {
        return PlayerPrefs.GetInt(HerbsKey + level, 0);
    }

    // GameManager calls this when she finishes a level
    public static void CompleteLevel(int level, int herbs)
    {
        if (level < 0)
        {
            return; // this scene is not in the list
        }

        // finishing level 0 means 2 levels are unlocked. Never go down when replaying an old level.
        int unlocked = Mathf.Min(level + 2, LevelScenes.Length);
        if (unlocked > PlayerPrefs.GetInt(UnlockedKey, 1))
        {
            PlayerPrefs.SetInt(UnlockedKey, unlocked);
        }

        if (herbs > GetBestHerbs(level))
        {
            PlayerPrefs.SetInt(HerbsKey + level, herbs);
        }

        PlayerPrefs.Save(); // write it now, in case the browser tab is closed
    }

    // which number is this scene? -1 if it is not a level
    public static int IndexOf(string sceneName)
    {
        return System.Array.IndexOf(LevelScenes, sceneName);
    }

    // true if this level number exists and its scene is in the build
    public static bool LevelExists(int level)
    {
        return level >= 0 && level < LevelScenes.Length
            && Application.CanStreamedLevelBeLoaded(LevelScenes[level]);
    }
}
