using UnityEngine;

public class DeathEffect : MonoBehaviour
{
    public float duration = 0.5f;
    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}
