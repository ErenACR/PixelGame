using UnityEngine;

public class BossController : EnemyController
{
    public int keyPartID = 0; // 1 or 2 for Level 1/2 bosses
    public bool isFinalBoss = false;

    public GameObject keyPrefab;

    protected override void Die()
    {
        if (keyPrefab != null)
        {
            GameObject key = Instantiate(keyPrefab, transform.position, Quaternion.identity);
            KeyPart kp = key.GetComponent<KeyPart>();
            if (kp != null)
            {
                kp.keyID = keyPartID;
                kp.isFinalKey = isFinalBoss;
            }
        }
        else
        {
            // Fallback if no key prefab assigned, just proceed
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CollectKeyPart(keyPartID, isFinalBoss);
            }
        }

        base.Die();
    }
}
