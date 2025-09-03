using System;
using UnityEngine;

public class EnemyCollider : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyEffect enemyEffect;
    
    private event Action<Enemy> OnCollide;

    private Enemy _enemy;


    public void Initialize(Action<Enemy> callback, Enemy enemy)
    {
        OnCollide += callback;

        _enemy = enemy;
    }
    
    private void Death()
    {
        enemyEffect.PlayDieExplosion();
        
        OnCollide?.Invoke(_enemy);
    }

    public void ApplyDamage()
    {
        Death();   
    }
}