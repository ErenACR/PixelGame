using UnityEngine;

public static class SaveSystem
{
    private const string KEY_SAVED_LEVEL = "SavedLevel";
    private const string KEY_KEYS_COLLECTED = "KeysCollected";
    private const string KEY_HAS_KEY1 = "HasKeyPart1";
    private const string KEY_HAS_KEY2 = "HasKeyPart2";
    private const string KEY_HAS_SAVE = "HasSave";

    public static bool HasSave()
    {
        return PlayerPrefs.GetInt(KEY_HAS_SAVE, 0) == 1;
    }

    public static void SaveProgress(int levelIndex, int keysCollected, bool hasKey1, bool hasKey2)
    {
        PlayerPrefs.SetInt(KEY_HAS_SAVE, 1);
        PlayerPrefs.SetInt(KEY_SAVED_LEVEL, levelIndex);
        PlayerPrefs.SetInt(KEY_KEYS_COLLECTED, keysCollected);
        PlayerPrefs.SetInt(KEY_HAS_KEY1, hasKey1 ? 1 : 0);
        PlayerPrefs.SetInt(KEY_HAS_KEY2, hasKey2 ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log($"Progress saved: Level {levelIndex}, Keys {keysCollected}");
    }

    public static int GetSavedLevel()
    {
        return PlayerPrefs.GetInt(KEY_SAVED_LEVEL, 0);
    }

    public static int GetSavedKeys()
    {
        return PlayerPrefs.GetInt(KEY_KEYS_COLLECTED, 0);
    }

    public static bool GetHasKey1()
    {
        return PlayerPrefs.GetInt(KEY_HAS_KEY1, 0) == 1;
    }

    public static bool GetHasKey2()
    {
        return PlayerPrefs.GetInt(KEY_HAS_KEY2, 0) == 1;
    }

    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(KEY_HAS_SAVE);
        PlayerPrefs.DeleteKey(KEY_SAVED_LEVEL);
        PlayerPrefs.DeleteKey(KEY_KEYS_COLLECTED);
        PlayerPrefs.DeleteKey(KEY_HAS_KEY1);
        PlayerPrefs.DeleteKey(KEY_HAS_KEY2);
        PlayerPrefs.Save();
        Debug.Log("Save data cleared.");
    }
}
