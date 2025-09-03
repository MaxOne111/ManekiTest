using UnityEngine;

public class ShootGroundButton : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;

    [SerializeField] private Transform shootPoint;


    private void Shoot()
    {
        Bullet bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
        
        bullet.Initialize(shootPoint);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerCollider playerCollider))
        {
            Shoot();
        }
    }
}