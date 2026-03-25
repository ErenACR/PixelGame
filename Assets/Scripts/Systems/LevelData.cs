using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewLevel", menuName = "Bullet Hell/Level")]
public class LevelData : ScriptableObject
{
    public string levelName;
    public List<WaveData> phases; // 3 phases
    public GameObject bossPrefab;
    public bool requiresKeys = false;
}
