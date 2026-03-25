using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public List<LevelData> levels;
    public float timeBetweenWaves = 5f;
    public ObjectPool enemyPool;
    public ObjectPool enemyBulletPool;

    [Header("Spawn Limits")]
    public int maxActiveEnemies = 8;
    public int enemiesPerPhase = 35;

    private int currentLevelIndex = 0;
    private int currentPhaseIndex = 0;
    private GameObject currentBoss;
    public int activeEnemies = 0;

    public void OnEnemyKilled()
    {
        activeEnemies--;
        if (activeEnemies < 0) activeEnemies = 0;
    }

    public void StartLevel(int levelIndex)
    {
        if (levelIndex >= levels.Count)
        {
            Debug.Log("All Levels Complete!");
            return;
        }

        LevelData level = levels[levelIndex];
        currentLevelIndex = levelIndex;
        currentPhaseIndex = 0;
        StartCoroutine(SpawnLevelRoutine(level));
    }

    private IEnumerator SpawnLevelRoutine(LevelData level)
    {
        // Announce Level Start
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowLevelPhaseText(level.levelName, 3f);
        }
        yield return new WaitForSeconds(3f);

        // Spawn Phases
        while (currentPhaseIndex < level.phases.Count)
        {
            // Announce Phase Start
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowLevelPhaseText("Phase " + (currentPhaseIndex + 1), 2f);
            }
            yield return new WaitForSeconds(2f);

            WaveData wave = level.phases[currentPhaseIndex];
            yield return new WaitForSeconds(wave.startDelay);

            // Fixed 35 enemies per phase
            int totalToSpawn = enemiesPerPhase;
            int spawned = 0;

            // Spawn enemies respecting the max active limit
            while (spawned < totalToSpawn)
            {
                // Wait until there's room for more enemies
                while (activeEnemies >= maxActiveEnemies)
                {
                    yield return new WaitForSeconds(0.3f);
                }

                SpawnEnemy(wave);
                spawned++;
                yield return new WaitForSeconds(wave.spawnInterval);
            }

            // Wait for all enemies to be defeated
            while (activeEnemies > 0)
            {
                yield return new WaitForSeconds(0.5f);
            }

            yield return new WaitForSeconds(timeBetweenWaves);
            currentPhaseIndex++;
        }

        // Spawn Boss
        if (level.bossPrefab != null)
        {
            Debug.Log("Spawning Boss!");
            currentBoss = Instantiate(level.bossPrefab, new Vector2(6, 0), Quaternion.identity);
            
            // Assign bullet pool to boss
            var executor = currentBoss.GetComponent<BulletPatternExecutor>();
            if (executor != null) executor.bulletPool = enemyBulletPool;

            var boss1Pattern = currentBoss.GetComponent<Boss1Pattern>();
            if (boss1Pattern != null) boss1Pattern.bulletPool = enemyBulletPool;

            var boss2Pattern = currentBoss.GetComponent<Boss2Pattern>();
            if (boss2Pattern != null) boss2Pattern.bulletPool = enemyBulletPool;

            // Wait for boss to die
            while (currentBoss != null)
            {
                yield return null;
            }
        }
    }

    private void SpawnEnemy(WaveData wave)
    {
        Vector2 position = wave.spawnPosition;
        if (wave.randomPosition)
        {
            position = new Vector2(
                Random.Range(wave.spawnArea.xMin, wave.spawnArea.xMax),
                Random.Range(wave.spawnArea.yMin, wave.spawnArea.yMax)
            );
        }

        GameObject prefabToSpawn = null;
        if (wave.enemyPrefabs != null && wave.enemyPrefabs.Count > 0)
        {
            prefabToSpawn = wave.enemyPrefabs[Random.Range(0, wave.enemyPrefabs.Count)];
        }

        if (prefabToSpawn == null) return;

        GameObject enemyObj = Instantiate(prefabToSpawn, position, Quaternion.identity);
        activeEnemies++;

        if (enemyObj != null && enemyBulletPool != null)
        {
            var executor = enemyObj.GetComponent<BulletPatternExecutor>();
            if (executor != null)
            {
                executor.bulletPool = enemyBulletPool;
            }
        }
    }
}
