using UnityEngine;
using System.Collections;

public class BombBehavior : MonoBehaviour
{
    public Vector2 targetPosition;
    public ObjectPool bulletPool;
    public float travelTime = 1f;
    public float explosionDelay = 2f;
    public int bulletCount = 12;
    public float bulletSpeed = 5f;

    private void Start()
    {
        StartCoroutine(BombRoutine());
    }

    private IEnumerator BombRoutine()
    {
        // Move to target
        float timer = 0;
        Vector2 startPos = transform.position;
        while (timer < travelTime)
        {
            timer += Time.deltaTime;
            float t = timer / travelTime;
            // Simple arc
            Vector2 pos = Vector2.Lerp(startPos, targetPosition, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * 2f; // Arc height
            transform.position = pos;
            yield return null;
        }

        // Wait for explosion
        yield return new WaitForSeconds(explosionDelay);

        // Explode
        Explode();
    }

    private void Explode()
    {
        if (bulletPool != null)
        {
            float angleStep = 360f / bulletCount;
            for (int i = 0; i < bulletCount; i++)
            {
                float angle = i * angleStep;
                GameObject obj = bulletPool.Get();
                obj.transform.position = transform.position;
                obj.transform.rotation = Quaternion.Euler(0, 0, angle);
                
                Bullet b = obj.GetComponent<Bullet>();
                if (b != null) b.Initialize(bulletPool, bulletSpeed, 1, true);
            }
        }

        Destroy(gameObject);
    }
}
