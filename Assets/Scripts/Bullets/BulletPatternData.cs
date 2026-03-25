using UnityEngine;

[CreateAssetMenu(fileName = "NewBulletPattern", menuName = "Bullet Hell/Bullet Pattern")]
public class BulletPatternData : ScriptableObject
{
    [Header("General")]
    public int bulletCount = 1;
    public float bulletSpeed = 5f;
    public int damage = 1;
    
    [Header("Timing")]
    public float startDelay = 0f;
    public float interval = 0.1f; // Time between individual bullets in a burst
    public float cooldown = 2f; // Time between bursts

    [Header("Shape")]
    public float startAngle = 0f;
    public float angleStep = 360f; // Spread over this angle
    public bool isRadial = false; // If true, angleStep is distributed over bulletCount (e.g. 360 / 10)
    public float rotationSpeed = 0f; // For rotating patterns
    
    [Header("Targeting")]
    public bool targetPlayer = false;
}
