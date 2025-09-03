using UnityEngine;
using Zenject;

public class PlayerEffects : MonoBehaviour
{
    [SerializeField] private DisableEffect dieExplosion;
    
    
    public void PlayDieExplosion()
    {
        Instantiate(dieExplosion, transform.position, Quaternion.identity);
    }
    
}