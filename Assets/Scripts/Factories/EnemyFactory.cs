using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class EnemyFactory : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    
    [SerializeField] private Enemy enemyPrefab;

    private List<Enemy> _enemies = new List<Enemy>(2);

    [Inject]
    private DiContainer _diContainer;

    public static event Action<Enemy> OnLastEnemyKilled;
    

    private void Start() => Spawn();

    private void Spawn()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            Enemy enemy = _diContainer.InstantiatePrefab(enemyPrefab, spawnPoints[i].position, Quaternion.identity, null)
                .GetComponent<Enemy>();
            _enemies.Add(enemy);
            
            enemy.Initialize(DestroyEnemy);
        }
    }

    public void EnableAttackMode()
    {
        for (int i = 0; i < _enemies.Count; i++)
            _enemies[i].EnableAttackMode();
    }

    private void DestroyEnemy(Enemy enemy)
    {
        if (_enemies.Count == 1)
            OnLastEnemyKilled?.Invoke(enemy);

        _enemies.Remove(enemy);
            
        Destroy(enemy.gameObject);
    }
}