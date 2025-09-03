using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform shootPosition;
    
    
    public void Shoot()
    {
        Bullet bullet = Instantiate(bulletPrefab, shootPosition.position, Quaternion.identity);
        bullet.Initialize(shootPosition);
    }
}