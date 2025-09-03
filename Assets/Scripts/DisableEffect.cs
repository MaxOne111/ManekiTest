using System.Collections;
using UnityEngine;

public class DisableEffect : MonoBehaviour
{
    private ParticleSystem _particleSystem;
    
    [SerializeField] private bool onDestroy;

    public ParticleSystem ParticleSystem => _particleSystem;
    

    private void Awake()
    {
        _particleSystem = GetComponent<ParticleSystem>();
    }

    private void OnEnable()
    {
        if (_particleSystem == null) return;

        _particleSystem.Play();
        
        StartCoroutine(WaitForCompletion());
    }

    private IEnumerator WaitForCompletion()
    {
        while (_particleSystem != null && _particleSystem.IsAlive(true))
            yield return null;
        
        if (onDestroy)
            Destroy(gameObject);
        else
            gameObject.SetActive(false);
    }

    public void Play()
    {
        gameObject.SetActive(true);
    }
}