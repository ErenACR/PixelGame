using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public int maxHealth = 5;
    public int scoreValue = 100;
    public GameObject deathEffect; // Optional

    private int currentHealth;
    
    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public bool isInvulnerable = false;

    public void TakeDamage(int damage)
    {
        if (isInvulnerable) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
            GameManager.Instance.OnEnemyKilled();
        }
        
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }
        
        Destroy(gameObject); // Or return to pool if enemies are pooled
    }
}
