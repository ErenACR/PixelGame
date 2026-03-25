using UnityEngine;
using System.Collections;

public class Boss2Pattern : MonoBehaviour
{
    public ObjectPool bulletPool;
    public GameObject bombPrefab;
    public Transform firePoint;
    public float patternInterval = 2f;
    public float specialAttackInterval = 25f;

    [Header("Dash Settings")]
    public float dashSpeed = 8f;
    public float waitAfterAttack = 2f;

    private Transform player;
    private Rigidbody2D playerRb;
    private EnemyController enemyController;
    private EnemyMovement enemyMovement;
    private float specialAttackTimer;
    private Vector3 originalScale;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerRb = p.GetComponent<Rigidbody2D>();
        }

        enemyController = GetComponent<EnemyController>();
        originalScale = transform.localScale;

        // Disable EnemyMovement — we handle movement ourselves
        enemyMovement = GetComponent<EnemyMovement>();
        if (enemyMovement != null) enemyMovement.enabled = false;

        StartCoroutine(BossCycleRoutine());
    }

    private void Update()
    {
        specialAttackTimer += Time.deltaTime;
    }

    /// <summary>
    /// Main boss loop: pick a point → dash there → attack → wait → repeat
    /// </summary>
    private IEnumerator BossCycleRoutine()
    {
        while (true)
        {
            // 1) Pick a random position
            Vector2 targetPos = GetRandomBossPosition();

            // 2) Dash to that position quickly
            yield return StartCoroutine(DashToPosition(targetPos));

            // 3) Execute attack
            if (specialAttackTimer >= specialAttackInterval)
            {
                yield return StartCoroutine(AirBombardmentAttack());
                specialAttackTimer = 0f;
            }
            else
            {
                yield return StartCoroutine(ExecuteRandomAttack());
            }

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

        float minX = horzExtent * 0.2f;
        float maxX = horzExtent - padding;
        float minY = -vertExtent + padding;
        float maxY = vertExtent - padding;

        return new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
    }

    private IEnumerator ExecuteRandomAttack()
    {
        int attackType = Random.Range(0, 2);

        if (attackType == 0)
        {
            yield return StartCoroutine(RadialAttack());
        }
        else
        {
            yield return StartCoroutine(TrackingAttack());
        }
    }

    private IEnumerator AirBombardmentAttack()
    {
        if (enemyController != null) enemyController.isInvulnerable = true;

        float floatDuration = 1f;
        float timer = 0f;
        Vector3 targetScale = originalScale * 1.2f;

        while (timer < floatDuration)
        {
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(originalScale, targetScale, timer / floatDuration);
            yield return null;
        }

        int bombCount = Random.Range(8, 16);
        for (int i = 0; i < bombCount; i++)
        {
            if (player != null && bombPrefab != null)
            {
                Vector2 predictedPos = (Vector2)player.position;
                if (playerRb != null)
                {
                    predictedPos += playerRb.linearVelocity * 1f;
                }

                predictedPos += Random.insideUnitCircle * 2f;

                Camera cam = Camera.main;
                if (cam != null)
                {
                    float vertExtent = cam.orthographicSize;
                    float horzExtent = vertExtent * Screen.width / Screen.height;
                    float padding = 0.5f;

                    float minX = cam.transform.position.x - horzExtent + padding;
                    float maxX = cam.transform.position.x + horzExtent - padding;
                    float minY = cam.transform.position.y - vertExtent + padding;
                    float maxY = cam.transform.position.y + vertExtent - padding;

                    predictedPos.x = Mathf.Clamp(predictedPos.x, minX, maxX);
                    predictedPos.y = Mathf.Clamp(predictedPos.y, minY, maxY);
                }

                GameObject bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity);
                BombBehavior bombScript = bomb.GetComponent<BombBehavior>();
                if (bombScript != null)
                {
                    bombScript.targetPosition = predictedPos;
                    bombScript.bulletPool = bulletPool;
                    bombScript.travelTime = 0.8f;
                }
            }
            yield return new WaitForSeconds(0.5f);
        }

        timer = 0f;
        while (timer < floatDuration)
        {
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(targetScale, originalScale, timer / floatDuration);
            yield return null;
        }
        transform.localScale = originalScale;

        if (enemyController != null) enemyController.isInvulnerable = false;
    }

    private IEnumerator RadialAttack()
    {
        int count = 16;
        float angleStep = 360f / count;
        for (int i = 0; i < count; i++)
        {
            FireBullet(i * angleStep, 6f);
        }
        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator TrackingAttack()
    {
        if (player == null) yield break;

        for (int i = 0; i < 8; i++)
        {
            Vector2 dir = (player.position - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            FireBullet(angle, 8f);
            yield return new WaitForSeconds(0.15f);
        }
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
