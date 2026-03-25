using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public GameObject continueButton;

    private void Start()
    {
        // Ensure LevelTransitionManager exists
        if (LevelTransitionManager.Instance == null)
        {
            var transitionObj = new GameObject("LevelTransitionManager");
            transitionObj.AddComponent<LevelTransitionManager>();
        }

        // Show/hide continue button based on save data
        if (continueButton != null)
        {
            continueButton.SetActive(SaveSystem.HasSave());
        }
    }

    public void StartGame()
    {
        // New game — clear old save, start from Level 1
        SaveSystem.ClearSave();
        if (LevelTransitionManager.Instance != null)
        {
            LevelTransitionManager.Instance.LoadLevel(0);
        }
        else
        {
            SceneManager.LoadScene("Level1");
        }
    }

    public void ContinueGame()
    {
        int savedLevel = SaveSystem.GetSavedLevel();
        Debug.Log($"Continuing from Level {savedLevel + 1}");
        if (LevelTransitionManager.Instance != null)
        {
            LevelTransitionManager.Instance.LoadLevel(savedLevel);
        }
        else
        {
            string sceneName = LevelTransitionManager.GetSceneNameForLevel(savedLevel);
            if (sceneName != null)
                SceneManager.LoadScene(sceneName);
        }
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
