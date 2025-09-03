using UnityEngine;

public class EnemyEffect : MonoBehaviour
{
    [SerializeField] private DisableEffect dieExplosion;
    
    
    public void PlayDieExplosion()
    {
        Instantiate(dieExplosion, transform.position, Quaternion.identity);
    }
}