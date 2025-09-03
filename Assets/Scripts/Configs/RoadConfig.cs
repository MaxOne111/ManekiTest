using UnityEngine;

[CreateAssetMenu(menuName = "Configs/RoadConfig")]
public class RoadConfig : ScriptableObject
{
    [Header("Spawn")]
    [SerializeField] private Obstacle obstaclePrefab;
    [SerializeField] private float spawnInterval = 2f;
    [Range(0f, 1f)] 
    [SerializeField] private float spawnChance = 1f;

    [Header("Obstacles movement params")]
    [SerializeField] private float jumpDistance = 1f;
    [SerializeField] private float jumpDuration = 0.3f;
    [SerializeField] private float jumpHeight = 0.5f;
    
    public Obstacle ObstaclePrefab => obstaclePrefab;
    public float SpawnInterval => spawnInterval;
    public float SpawnChance => spawnChance;
    
    public float JumpDistance => jumpDistance;
    public float JumpDuration => jumpDuration;
    public float JumpHeight => jumpHeight;
}