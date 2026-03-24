using UnityEngine;

public static class SaveSystem
{
    private const string LEVEL_TIME_KEY = "LevelTime_";
    private const string LEVEL_UNLOCK_KEY = "LevelUnlocked"; // stocke le dernier niveau débloqué

    /// Sauvegarde le meilleur temps pour un niveau donné (en secondes)
    public static void SaveLevelTime(int levelIndex, float time)
    {
        string key = LEVEL_TIME_KEY + levelIndex;
        float bestTime = PlayerPrefs.GetFloat(key, float.MaxValue);

        if (time < bestTime)
        {
            PlayerPrefs.SetFloat(key, time);
            PlayerPrefs.Save();
        }
        UnlockNextLevel(levelIndex);
    }

    /// Récupère le meilleur temps du niveau (retourne -1 si aucun)
    public static float LoadLevelTime(int levelIndex)
    {
        string key = LEVEL_TIME_KEY + levelIndex;
        return PlayerPrefs.GetFloat(key, -1f);
    }

    /// Réinitialise le meilleur temps d’un niveau
    public static void ResetLevelTime(int levelIndex)
    {
        string key = LEVEL_TIME_KEY + levelIndex;
        PlayerPrefs.DeleteKey(key);
    }

    /// Réinitialise tous les temps et niveaux
    public static void ResetAll()
    {
        PlayerPrefs.DeleteAll();
    }

    /// Débloque le niveau suivant
    public static void UnlockNextLevel(int currentLevel)
    {
        int unlockedLevel = PlayerPrefs.GetInt(LEVEL_UNLOCK_KEY, 1);

        // Si le niveau terminé est égal au dernier débloqué, on débloque le suivant
        if (currentLevel >= unlockedLevel)
        {
            PlayerPrefs.SetInt(LEVEL_UNLOCK_KEY, currentLevel + 1);
            PlayerPrefs.Save();
        }
    }

    /// Récupère le dernier niveau débloqué
    public static int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt(LEVEL_UNLOCK_KEY, 1);
    }

    /// Force le déblocage d’un niveau spécifique (utile pour debug)
    public static void ForceUnlockLevel(int levelIndex)
    {
        PlayerPrefs.SetInt(LEVEL_UNLOCK_KEY, levelIndex);
        PlayerPrefs.Save();
    }
}
