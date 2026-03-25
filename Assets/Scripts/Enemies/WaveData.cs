using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewWave", menuName = "Bullet Hell/Wave")]
public class WaveData : ScriptableObject
{
    public List<GameObject> enemyPrefabs; // Changed to list for mixed waves
    public int count = 5;
    public float spawnInterval = 1f;
    public float startDelay = 0f;
    public Vector2 spawnPosition; // Or use spawn points
    public bool randomPosition = false;
    public Rect spawnArea;
}
