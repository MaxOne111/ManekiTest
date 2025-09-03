using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class ObstacleFactory : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform targetPoint;

    [Range(0, 1f)]
    [SerializeField] private float startSpawnChance;
    
    private RoadConfig _config;

    private Coroutine _spawnRoutine;

    public void Init(RoadConfig config)
    {
        _config = config;
        
        PrepopulateObstacles();

        if (_spawnRoutine != null)
            StopCoroutine(_spawnRoutine);

        _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private void PrepopulateObstacles()
    {
        float distance = Vector3.Distance(spawnPoint.position, targetPoint.position);
        int count = Mathf.FloorToInt(distance / _config.JumpDistance);

        for (int i = 0; i < count; i++)
        {
            if (Random.value > startSpawnChance)
                continue;

            Vector3 pos = Vector3.Lerp(spawnPoint.position, targetPoint.position, (float)i / count);
            SpawnObstacleAt(pos);
        }
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(_config.SpawnInterval);

            if (Random.value <= _config.SpawnChance)
                SpawnObstacleAt(spawnPoint.position);
        }
    }

    private void SpawnObstacleAt(Vector3 position)
    {
        Obstacle obstacle = Instantiate(_config.ObstaclePrefab, position, Quaternion.identity);
        if (obstacle != null)
        {
            obstacle.Initialize(targetPoint, _config);
        }
    }
}