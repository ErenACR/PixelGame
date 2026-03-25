using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int score;
    public float survivalTime;
    public bool isGameOver;

    public GameObject player;
    public GameObject enemySpawner;

    [Header("Level Info")]
    public int currentLevelIndex = 0; // 0=Level1, 1=Level2, 2=Level3

    public bool hasKeyPart1 = false;
    public bool hasKeyPart2 = false;
    public int keysCollected = 0;
    public int totalKeys = 2;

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
        // Load saved key state
        hasKeyPart1 = SaveSystem.GetHasKey1();
        hasKeyPart2 = SaveSystem.GetHasKey2();
        keysCollected = SaveSystem.GetSavedKeys();

        StartGame();
    }

    private void Update()
    {
        if (!isGameOver && Time.timeScale > 0)
        {
            survivalTime += Time.deltaTime;
        }
    }

    public void StartGame()
    {
        isGameOver = false;
        score = 0;
        survivalTime = 0;
        Time.timeScale = 1;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateKeyCount(keysCollected, totalKeys);
        }

        if (player != null) player.SetActive(true);
        if (enemySpawner != null)
        {
            enemySpawner.SetActive(true);
            // Each level scene has its own EnemySpawner with only 1 level in the list
            enemySpawner.GetComponent<EnemySpawner>().StartLevel(0);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
    }

    public void OnEnemyKilled()
    {
        if (enemySpawner != null)
        {
            var spawner = enemySpawner.GetComponent<EnemySpawner>();
            if (spawner != null)
            {
                spawner.OnEnemyKilled();
            }
        }
    }

    public void OnBossDefeated(int keyID, bool isFinal)
    {
        Debug.Log($"Boss Defeated: KeyID {keyID}, Final: {isFinal}");
    }

    public void CollectKeyPart(int keyID, bool isFinal)
    {
        if (keyID == 1 && !hasKeyPart1)
        {
            hasKeyPart1 = true;
            keysCollected++;
        }
        if (keyID == 2 && !hasKeyPart2)
        {
            hasKeyPart2 = true;
            keysCollected++;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateKeyCount(keysCollected, totalKeys);
        }

        Debug.Log($"Key Part {keyID} Collected! Total: {keysCollected}/{totalKeys}");

        if (isFinal)
        {
            Debug.Log("YOU WIN!");
            SaveSystem.ClearSave();
            WinGame();
        }
        else
        {
            // Save progress and go to next level
            int nextLevel = currentLevelIndex + 1;
            SaveSystem.SaveProgress(nextLevel, keysCollected, hasKeyPart1, hasKeyPart2);
            GoToNextLevel(nextLevel);
        }
    }

    private void GoToNextLevel(int nextLevelIndex)
    {
        // Check key gate for Level 3 (index 2)
        if (nextLevelIndex == 2 && keysCollected < totalKeys)
        {
            Debug.Log($"Not enough keys! {keysCollected}/{totalKeys}");
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowKeyGateFailure();
            }
            return;
        }

        if (LevelTransitionManager.Instance != null)
        {
            LevelTransitionManager.Instance.LoadLevel(nextLevelIndex);
        }
        else
        {
            // Fallback without transition
            string sceneName = LevelTransitionManager.GetSceneNameForLevel(nextLevelIndex);
            if (sceneName != null)
            {
                Time.timeScale = 1;
                SceneManager.LoadScene(sceneName);
            }
        }
    }

    public void WinGame()
    {
        isGameOver = true;
        Time.timeScale = 0;
        Debug.Log("YOU WIN! Score: " + score + " Time: " + survivalTime);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowWinScreen(score, survivalTime);
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0;
        Debug.Log("Game Over! Score: " + score + " Time: " + survivalTime);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver(score);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1;
        if (LevelTransitionManager.Instance != null)
        {
            LevelTransitionManager.Instance.LoadSceneWithTransition("MainMenu");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
