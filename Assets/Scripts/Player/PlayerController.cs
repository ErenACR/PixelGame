using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float acceleration = 50f;
    public float deceleration = 50f;
    public RectTransform arenaBounds; // Or use Collider bounds

    [Header("Combat")]
    public int maxHealth = 3;
    public float invincibilityDuration = 1.5f;
    public float fireRate = 0.1f;
    public Transform firePoint;
    public ObjectPool bulletPool;

    [Header("Visuals")]
    public SpriteRenderer spriteRenderer;
    public Color damageColor = Color.red;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 currentVelocity;
    private int currentHealth;
    private bool isInvincible;
    private float nextFireTime;
    private bool isFiring;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnAttack(InputValue value)
    {
        // Keep this for Gamepad/other support if needed, 
        // but Update will override for Mouse if present.
        isFiring = value.isPressed;
    }

    private void Update()
    {
        // Explicitly check Mouse Left Button as requested
        if (Mouse.current != null)
        {
            isFiring = Mouse.current.leftButton.isPressed;
        }

        HandleShooting();
    }

    private void FixedUpdate()
    {
        HandleMovement();
        ClampPosition();
    }

    private void HandleMovement()
    {
        Vector2 targetVelocity = moveInput * moveSpeed;
        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, (moveInput.magnitude > 0 ? acceleration : deceleration) * Time.fixedDeltaTime);
        rb.linearVelocity = currentVelocity;
    }

    private void ClampPosition()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * Screen.width / Screen.height;

        // Adjust for player size
        float paddingX = 0.5f;
        float paddingY = 0.5f;

        if (spriteRenderer != null)
        {
            // Add a small buffer to ensure it doesn't touch the edge
            paddingX = spriteRenderer.bounds.extents.x + 0.1f;
            paddingY = spriteRenderer.bounds.extents.y + 0.1f;
        }

        float minX = cam.transform.position.x - horzExtent + paddingX;
        float maxX = cam.transform.position.x + horzExtent - paddingX;
        float minY = cam.transform.position.y - vertExtent + paddingY;
        float maxY = cam.transform.position.y + vertExtent - paddingY;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }

    private void HandleShooting()
    {
        if (isFiring && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        if (bulletPool != null)
        {
            GameObject bulletObj = bulletPool.Get();
            bulletObj.transform.position = firePoint.position;
            // Rotate -90 degrees to shoot right (Bullet moves "up" locally)
            bulletObj.transform.rotation = Quaternion.Euler(0, 0, -90); 
            
            Bullet bullet = bulletObj.GetComponent<Bullet>();
            if (bullet != null)
            {
                bullet.Initialize(bulletPool, 20f, 1, false);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityRoutine());
        }
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        Color originalColor = spriteRenderer.color;
        
        float timer = 0;
        while (timer < invincibilityDuration)
        {
            spriteRenderer.color = damageColor;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(0.1f);
            timer += 0.2f;
        }

        spriteRenderer.color = originalColor;
        isInvincible = false;
    }

    private void Die()
    {
        Debug.Log("Player Died");
        gameObject.SetActive(false);
        // Notify Game Manager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
