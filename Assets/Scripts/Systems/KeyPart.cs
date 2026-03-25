using UnityEngine;

public class KeyPart : MonoBehaviour
{
    public int keyID; // 1 or 2
    public bool isFinalKey = false;

    [Header("Glow Effect")]
    public float pulseSpeed = 2f;
    public float minScale = 0.8f;
    public float maxScale = 1.2f;
    public float glowMinAlpha = 0.6f;
    public float glowMaxAlpha = 1f;

    private SpriteRenderer spriteRenderer;
    private Vector3 baseScale;
    private Color baseColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;

        if (spriteRenderer != null)
        {
            // Set a golden/yellow color for the key
            baseColor = new Color(1f, 0.85f, 0.1f, 1f);
            spriteRenderer.color = baseColor;
        }
    }

    private void Update()
    {
        // Pulsing scale animation
        float pulse = Mathf.Sin(Time.time * pulseSpeed) * 0.5f + 0.5f; // 0 to 1
        float scaleFactor = Mathf.Lerp(minScale, maxScale, pulse);
        transform.localScale = baseScale * scaleFactor;

        // Pulsing alpha/brightness
        if (spriteRenderer != null)
        {
            float alpha = Mathf.Lerp(glowMinAlpha, glowMaxAlpha, pulse);
            Color c = baseColor;
            c.a = alpha;
            spriteRenderer.color = c;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CollectKeyPart(keyID, isFinalKey);
            }
            Destroy(gameObject);
        }
    }
}
