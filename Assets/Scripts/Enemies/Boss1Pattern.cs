using UnityEngine;
using System.Collections;

public class Boss1Pattern : MonoBehaviour
{
    public ObjectPool bulletPool;
    public GameObject bombPrefab;
    public GameObject minionPrefab;
    public Transform firePoint;
    public float patternInterval = 2f;
    public int maxMinions = 4;

    [Header("Dash Settings")]
    public float dashSpeed = 8f;
    public float waitAfterAttack = 2f;

    private Transform player;
    private int currentMinionCount = 0;
    private EnemyMovement enemyMovement;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        // Disable EnemyMovement — we handle movement ourselves
        enemyMovement = GetComponent<EnemyMovement>();
        if (enemyMovement != null) enemyMovement.enabled = false;

        StartCoroutine(BossCycleRoutine());
    }

    public void OnMinionDied()
    {
        currentMinionCount--;
        if (currentMinionCount < 0) currentMinionCount = 0;
    }

    /// <summary>
    /// Main boss loop: pick a point → dash there → attack → wait → repeat
    /// </summary>
    private IEnumerator BossCycleRoutine()
    {
        while (true)
        {
            // 1) Pick a random position in the right portion of the screen
            Vector2 targetPos = GetRandomBossPosition();

            // 2) Dash to that position quickly
            yield return StartCoroutine(DashToPosition(targetPos));

            // 3) Execute an attack pattern
            yield return StartCoroutine(ExecuteRandomAttack());

            // 4) Wait before next cycle
            yield return new WaitForSeconds(waitAfterAttack);
        }
    }

    private IEnumerator DashToPosition(Vector2 targetPos)
    {
        while (Vector2.Distance(transform.position, targetPos) > 0.05f)
        {
            transform.position = Vector2.MoveTowards(transform.position, targetPos, dashSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = targetPos;
    }

    private Vector2 GetRandomBossPosition()
    {
        Camera cam = Camera.main;
        if (cam == null) return transform.position;

        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * Screen.width / Screen.height;
        float padding = 1f;

        // Boss moves in the right 40% of the screen
        float minX = horzExtent * 0.2f;
        float maxX = horzExtent - padding;
        float minY = -vertExtent + padding;
        float maxY = vertExtent - padding;

        return new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
    }

    private IEnumerator ExecuteRandomAttack()
    {
        int attackType = Random.Range(0, 12);

        if (attackType < 5)
        {
            yield return StartCoroutine(RadialAttack());
        }
        else if (attackType < 8)
        {
            yield return StartCoroutine(TrackingAttack());
        }
        else if (attackType < 10)
        {
            yield return StartCoroutine(BombAttack());
        }
        else
        {
            yield return StartCoroutine(SpawnMinions());
        }
    }

    private IEnumerator SpawnMinions()
    {
        if (minionPrefab == null || currentMinionCount >= maxMinions) yield break;

        int countToSpawn = Random.Range(1, 3);
        for (int i = 0; i < countToSpawn; i++)
        {
            if (currentMinionCount >= maxMinions) break;

            Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle * 2f;
            GameObject minion = Instantiate(minionPrefab, spawnPos, Quaternion.identity);

            var enemyCtrl = minion.GetComponent<EnemyController>();
            if (enemyCtrl != null)
            {
                var notifier = minion.AddComponent<MinionDeathNotifier>();
                notifier.boss = this;
            }

            var executor = minion.GetComponent<BulletPatternExecutor>();
            if (executor != null) executor.bulletPool = bulletPool;

            if (GameManager.Instance != null && GameManager.Instance.enemySpawner != null)
            {
                var spawner = GameManager.Instance.enemySpawner.GetComponent<EnemySpawner>();
                if (spawner != null) spawner.activeEnemies++;
            }

            currentMinionCount++;
            yield return new WaitForSeconds(0.5f);
        }
    }

    private IEnumerator RadialAttack()
    {
        int count = 12;
        float angleStep = 360f / count;
        for (int i = 0; i < count; i++)
        {
            FireBullet(i * angleStep, 5f);
        }
        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator TrackingAttack()
    {
        if (player == null) yield break;

        for (int i = 0; i < 5; i++)
        {
            Vector2 dir = (player.position - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            FireBullet(angle, 7f);
            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator BombAttack()
    {
        if (player == null || bombPrefab == null) yield break;

        Vector2 targetPos = player.position;

        GameObject bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity);
        BombBehavior bombScript = bomb.GetComponent<BombBehavior>();
        if (bombScript != null)
        {
            bombScript.targetPosition = targetPos;
            bombScript.bulletPool = bulletPool;
        }

        yield return new WaitForSeconds(1f);
    }

    private void FireBullet(float angle, float speed)
    {
        if (bulletPool == null) return;
        GameObject obj = bulletPool.Get();
        obj.transform.position = firePoint != null ? firePoint.position : transform.position;
        obj.transform.rotation = Quaternion.Euler(0, 0, angle);

        Bullet b = obj.GetComponent<Bullet>();
        if (b != null) b.Initialize(bulletPool, speed, 1, true);
    }
}
