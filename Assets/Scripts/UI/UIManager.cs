using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI keyCountText;

    [Header("Screens")]
    public GameObject gameOverScreen;
    public GameObject pauseMenu;
    public GameObject keyGateFailScreen;
    public GameObject winScreen;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI levelPhaseText;
    public TextMeshProUGUI keyGateFailText;
    public TextMeshProUGUI winScoreText;
    public TextMeshProUGUI winTimeText;

    private bool isPaused = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Hide overlay screens
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (keyGateFailScreen != null) keyGateFailScreen.SetActive(false);
        if (winScreen != null) winScreen.SetActive(false);

        // Show HUD
        if (scoreText != null) scoreText.gameObject.SetActive(true);
        if (timerText != null) timerText.gameObject.SetActive(true);
        if (healthText != null) healthText.gameObject.SetActive(true);
        if (keyCountText != null) keyCountText.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (GameManager.Instance != null && !GameManager.Instance.isGameOver && Time.timeScale > 0)
        {
            if (scoreText != null)
                scoreText.text = "Score: " + GameManager.Instance.score;

            if (timerText != null)
                timerText.text = "Time: " + GameManager.Instance.survivalTime.ToString("F2");
        }
    }

    public void TogglePause()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        isPaused = !isPaused;

        if (pauseMenu != null)
            pauseMenu.SetActive(isPaused);

        Time.timeScale = isPaused ? 0 : 1;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pauseMenu != null) pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void ShowGameOver(int score)
    {
        if (keyGateFailScreen != null)
            keyGateFailScreen.SetActive(false);

        if (gameOverScreen != null)
            gameOverScreen.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + score;
    }

    public void ShowLevelPhaseText(string text, float duration)
    {
        if (levelPhaseText != null)
        {
            levelPhaseText.text = text;
            levelPhaseText.gameObject.SetActive(true);
            StartCoroutine(HideLevelPhaseText(duration));
        }
    }

    private System.Collections.IEnumerator HideLevelPhaseText(float duration)
    {
        yield return new WaitForSeconds(duration);
        if (levelPhaseText != null)
        {
            levelPhaseText.gameObject.SetActive(false);
        }
    }

    public void RestartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }

    public void ReturnToMenu()
    {
        if (keyGateFailScreen != null) keyGateFailScreen.SetActive(false);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (winScreen != null) winScreen.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToMenu();
        }
    }

    public void ShowWinScreen(int score, float time)
    {
        if (winScreen != null)
            winScreen.SetActive(true);

        if (winScoreText != null)
            winScoreText.text = "Score: " + score;

        if (winTimeText != null)
            winTimeText.text = "Time: " + time.ToString("F2") + "s";
    }

    public void UpdateKeyCount(int current, int total)
    {
        if (keyCountText != null)
        {
            keyCountText.text = $"{current}/{total}";
        }
    }

    public void ShowKeyGateFailure()
    {
        if (keyGateFailScreen != null)
        {
            keyGateFailScreen.SetActive(true);
        }

        if (keyGateFailText != null)
        {
            keyGateFailText.text = "Yeterli anahtar parçası bulamadın!";
        }

        Time.timeScale = 0;
        StartCoroutine(ReturnToMenuAfterDelay(3f));
    }

    private System.Collections.IEnumerator ReturnToMenuAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        if (keyGateFailScreen != null)
        {
            keyGateFailScreen.SetActive(false);
        }
        Time.timeScale = 1;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToMenu();
        }
    }
}
