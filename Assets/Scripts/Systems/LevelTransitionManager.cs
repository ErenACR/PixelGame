using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LevelTransitionManager : MonoBehaviour
{
    public static LevelTransitionManager Instance { get; private set; }

    // Scene names for each level (index 0 = Level1, 1 = Level2, 2 = Level3)
    public static readonly string[] LevelSceneNames = { "Level1", "Level2", "Level3" };
    public static readonly string[] LevelDisplayNames = { "Level 1", "Level 2", "Level 3" };

    private Canvas transitionCanvas;
    private Image fadeImage;
    private TextMeshProUGUI levelText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CreateTransitionUI();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void CreateTransitionUI()
    {
        // Create a canvas that persists across scenes
        transitionCanvas = gameObject.AddComponent<Canvas>();
        transitionCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        transitionCanvas.sortingOrder = 999; // Always on top

        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800, 600);

        // Black fade image
        var fadeObj = new GameObject("FadeImage");
        fadeObj.transform.SetParent(transform, false);
        fadeImage = fadeObj.AddComponent<Image>();
        fadeImage.color = new Color(0, 0, 0, 0);
        fadeImage.raycastTarget = false;
        var fadeRect = fadeObj.GetComponent<RectTransform>();
        fadeRect.anchorMin = Vector2.zero;
        fadeRect.anchorMax = Vector2.one;
        fadeRect.sizeDelta = Vector2.zero;

        // Level name text
        var textObj = new GameObject("LevelText");
        textObj.transform.SetParent(transform, false);
        levelText = textObj.AddComponent<TextMeshProUGUI>();
        levelText.text = "";
        levelText.fontSize = 64;
        levelText.alignment = TextAlignmentOptions.Center;
        levelText.color = Color.white;
        levelText.raycastTarget = false;
        var textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        // Start hidden
        transitionCanvas.enabled = false;
    }

    public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= LevelSceneNames.Length)
        {
            Debug.LogError($"Invalid level index: {levelIndex}");
            return;
        }

        StartCoroutine(TransitionToScene(LevelSceneNames[levelIndex], LevelDisplayNames[levelIndex]));
    }

    public void LoadSceneWithTransition(string sceneName, string displayText = null)
    {
        StartCoroutine(TransitionToScene(sceneName, displayText));
    }

    private IEnumerator TransitionToScene(string sceneName, string displayText)
    {
        transitionCanvas.enabled = true;
        levelText.text = "";

        // Fade to black
        float duration = 0.5f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeImage.color = Color.black;

        // Show level name
        if (!string.IsNullOrEmpty(displayText))
        {
            levelText.text = displayText;
        }

        // Load scene
        Time.timeScale = 1;
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Keep text visible for a moment
        if (!string.IsNullOrEmpty(displayText))
        {
            yield return new WaitForSecondsRealtime(1.5f);
        }

        // Fade from black
        levelText.text = "";
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = 1f - Mathf.Clamp01(elapsed / duration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeImage.color = new Color(0, 0, 0, 0);
        transitionCanvas.enabled = false;
    }

    public static string GetSceneNameForLevel(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < LevelSceneNames.Length)
            return LevelSceneNames[levelIndex];
        return null;
    }
}
