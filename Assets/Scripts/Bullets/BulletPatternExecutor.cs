using UnityEngine;
using System.Collections;

public class BulletPatternExecutor : MonoBehaviour
{
    public BulletPatternData patternData;
    public ObjectPool bulletPool;
    public Transform firePoint;

    private Transform playerTransform;
    private float currentRotation;

    private void OnEnable()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        
        if (patternData != null)
        {
            StartCoroutine(ExecutePatternRoutine());
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator ExecutePatternRoutine()
    {
        yield return new WaitForSeconds(patternData.startDelay);

        while (true)
        {
            float baseAngle = patternData.startAngle;
            if (patternData.targetPlayer && playerTransform != null)
            {
                Vector2 direction = playerTransform.position - transform.position;
                baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f; // Adjust for Up being 0
            }

            baseAngle += currentRotation;

            for (int i = 0; i < patternData.bulletCount; i++)
            {
                float angle = baseAngle;
                
                if (patternData.isRadial)
                {
                    angle += (patternData.angleStep / patternData.bulletCount) * i;
                }
                else
                {
                    angle += patternData.angleStep * i;
                }

                FireBullet(angle);

                if (patternData.interval > 0)
                {
                    yield return new WaitForSeconds(patternData.interval);
                }
            }

            currentRotation += patternData.rotationSpeed;
            yield return new WaitForSeconds(patternData.cooldown);
        }
    }

    private void FireBullet(float angle)
    {
        if (bulletPool == null) return;

        GameObject bulletObj = bulletPool.Get();
        bulletObj.transform.position = firePoint != null ? firePoint.position : transform.position;
        bulletObj.transform.rotation = Quaternion.Euler(0, 0, angle);

        Bullet bullet = bulletObj.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.Initialize(bulletPool, patternData.bulletSpeed, patternData.damage, true);
        }
    }
}
