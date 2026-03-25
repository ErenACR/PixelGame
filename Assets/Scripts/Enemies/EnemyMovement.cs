using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public enum MovementType { Straight, Orbit, Tracking, Wander, Flee }
    public MovementType movementType;
    public float speed = 3f;
    public Transform target; // Usually the player
    public Vector2 direction = Vector2.down; // For straight movement

    // Orbit parameters
    public float orbitRadius = 5f;
    public float orbitSpeed = 1f;
    private float orbitAngle;

    // Wander parameters
    public Rect wanderArea;
    private Vector2 wanderTarget;
    private bool wanderInitialized = false;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }

        // Initialize wander for both Wander and Flee types
        if (movementType == MovementType.Wander || movementType == MovementType.Flee)
        {
            InitializeWanderArea();
            SetNewWanderTarget();
        }
    }

    private void Update()
    {
        switch (movementType)
        {
            case MovementType.Straight:
                transform.Translate(direction * speed * Time.deltaTime);
                break;
            case MovementType.Tracking:
                if (target != null)
                {
                    Vector2 dir = (target.position - transform.position).normalized;
                    transform.Translate(dir * speed * Time.deltaTime);
                }
                break;
            case MovementType.Orbit:
                if (target != null)
                {
                    orbitAngle += orbitSpeed * Time.deltaTime;
                    float x = target.position.x + Mathf.Cos(orbitAngle) * orbitRadius;
                    float y = target.position.y + Mathf.Sin(orbitAngle) * orbitRadius;
                    transform.position = new Vector2(x, y);
                }
                break;
            case MovementType.Wander:
                Wander();
                break;
            case MovementType.Flee:
                Flee();
                break;
        }
    }

    private void InitializeWanderArea()
    {
        if (wanderArea.width > 0 && wanderArea.height > 0) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * Screen.width / Screen.height;
        float padding = 0.5f;

        // Right 40% of the screen so enemies have room to move
        float rightEdge = horzExtent - padding;
        float leftEdge = horzExtent * 0.2f;

        wanderArea = new Rect(leftEdge, -vertExtent + padding, rightEdge - leftEdge, (vertExtent - padding) * 2f);
        wanderInitialized = true;
    }

    private void Flee()
    {
        if (!wanderInitialized) InitializeWanderArea();

        // Flee from player bullets
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 3f);
        Vector2 fleeDir = Vector2.zero;
        int count = 0;

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Bullet"))
            {
                var bullet = hit.GetComponent<Bullet>();
                if (bullet != null && !bullet.isEnemyBullet)
                {
                    Vector2 dir = (transform.position - hit.transform.position).normalized;
                    fleeDir += dir;
                    count++;
                }
            }
        }

        if (count > 0)
        {
            // Flee away from bullets
            Vector2 fleeTarget = (Vector2)transform.position + fleeDir.normalized * 2f;
            fleeTarget.x = Mathf.Clamp(fleeTarget.x, wanderArea.xMin, wanderArea.xMax);
            fleeTarget.y = Mathf.Clamp(fleeTarget.y, wanderArea.yMin, wanderArea.yMax);
            transform.position = Vector2.MoveTowards(transform.position, fleeTarget, speed * 1.5f * Time.deltaTime);
            SetNewWanderTarget();
        }
        else
        {
            // No bullets nearby — keep wandering continuously
            Wander();
        }
    }

    private void Wander()
    {
        if (!wanderInitialized) InitializeWanderArea();

        transform.position = Vector2.MoveTowards(transform.position, wanderTarget, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, wanderTarget) < 0.15f)
        {
            SetNewWanderTarget();
        }
    }

    private void SetNewWanderTarget()
    {
        if (!wanderInitialized) InitializeWanderArea();

        // Pick a random point inside the wander area (not relative to current pos)
        // This ensures the enemy always has a valid destination to move to
        float x = Random.Range(wanderArea.xMin, wanderArea.xMax);
        float y = Random.Range(wanderArea.yMin, wanderArea.yMax);

        wanderTarget = new Vector2(x, y);

        // Make sure the target is at least 1 unit away so movement is visible
        int safety = 0;
        while (Vector2.Distance(transform.position, wanderTarget) < 1f && safety < 10)
        {
            x = Random.Range(wanderArea.xMin, wanderArea.xMax);
            y = Random.Range(wanderArea.yMin, wanderArea.yMax);
            wanderTarget = new Vector2(x, y);
            safety++;
        }
    }
}
