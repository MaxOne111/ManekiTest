using System;
using UnityEngine;

public class ChestFactory : MonoBehaviour
{
    [SerializeField] private Chest chestPrefab;

    public static event Action<Chest> OnChestSpawned;


    private void OnEnable()
    {
        EnemyFactory.OnLastEnemyKilled += Spawn;
    }

    private void Spawn(Enemy enemy)
    {
        Vector3 chestPosition = new Vector3(enemy.transform.position.x, 0, enemy.transform.position.z);
            
        Chest chest = Instantiate(chestPrefab, chestPosition, Quaternion.identity);
        
        OnChestSpawned?.Invoke(chest);
    }
    
    private void OnDisable()
    {
        EnemyFactory.OnLastEnemyKilled -= Spawn;
    }
}