using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    
    [SerializeField] private float destroyDelay = 2f;

    private Transform _transform;

    private Vector3 _direction;
    

    private void Awake()
    {
        _transform = transform;
    }

    private void Start()
    {
        Destroy(gameObject, destroyDelay);

        StartCoroutine(Movement());
    }

    public void Initialize(Transform shootPos)
    {
        _direction = shootPos.forward;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IDamageable damageable))
        {
            damageable.ApplyDamage();
            
            Destroy(gameObject);
        }
            
    }

    private IEnumerator Movement()
    {
        while (true)
        {
            _transform.Translate(_direction * moveSpeed * Time.deltaTime);

            yield return null;
        }
    }
}

public interface IDamageable
{
    void ApplyDamage();
}