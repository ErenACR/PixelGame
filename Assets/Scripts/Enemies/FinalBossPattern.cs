using UnityEngine;
using System.Collections;

/// <summary>
/// Controls the FinalBoss movement cycle: dash to a point → fire pattern → wait → repeat.
/// Works alongside BulletPatternExecutor by enabling/disabling it at the right moments.
/// </summary>
public class FinalBossPattern : MonoBehaviour
{
    [Header("Dash Settings")]
    public float dashSpeed = 10f;
    public float waitAfterAttack = 2f;
    public float attackDuration = 3f; // How long the boss fires at each position

    private EnemyMovement enemyMovement;
    private BulletPatternExecutor patternExecutor;

    private void Start()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        if (enemyMovement != null) enemyMovement.enabled = false;

        patternExecutor = GetComponent<BulletPatternExecutor>();
        if (patternExecutor != null) patternExecutor.enabled = false;

        StartCoroutine(BossCycleRoutine());
    }

    private IEnumerator BossCycleRoutine()
    {
        while (true)
        {
            // 1) Pick a random position
            Vector2 targetPos = GetRandomBossPosition();

            // 2) Dash to that position quickly
            yield return StartCoroutine(DashToPosition(targetPos));

            // 3) Enable firing pattern for a duration
            if (patternExecutor != null)
            {
                patternExecutor.enabled = true;
            }

            yield return new WaitForSeconds(attackDuration);

            // 4) Disable firing
            if (patternExecutor != null)
            {
                patternExecutor.enabled = false;
            }

            // 5) Wait before next cycle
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
}
