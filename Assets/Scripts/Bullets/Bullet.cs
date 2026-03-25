using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 1;
    public float lifetime = 5f;
    public bool isEnemyBullet = false;

    private float lifeTimer;
    private ObjectPool pool;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Initialize(ObjectPool ownerPool, float speed, int damage, bool isEnemyBullet)
    {
        this.pool = ownerPool;
        this.speed = speed;
        this.damage = damage;
        this.isEnemyBullet = isEnemyBullet;
        this.lifeTimer = lifetime;

        if (sr == null) sr = GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.color = Color.white; // All bullets white
        }
    }

    private void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        // Check if out of screen bounds
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);
        if (viewportPos.x < 0 || viewportPos.x > 1 || viewportPos.y < 0 || viewportPos.y > 1)
        {
            ReturnToPool();
            return;
        }

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0)
        {
            ReturnToPool();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore collision with other bullets to prevent self-destruction
        if (other.CompareTag("Bullet")) return;

        if (isEnemyBullet)
        {
            if (other.CompareTag("Player"))
            {
                // Deal damage to player
                var player = other.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.TakeDamage(damage);
                }
                ReturnToPool();
            }
        }
        else
        {
            if (other.CompareTag("Enemy"))
            {
                // Deal damage to enemy
                var enemy = other.GetComponent<EnemyController>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
                ReturnToPool();
            }
        }
    }

    public void ReturnToPool()
    {
        if (pool != null)
        {
            pool.ReturnToPool(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
