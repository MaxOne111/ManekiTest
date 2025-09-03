using UnityEngine;
using Zenject;

public class PlayerCollider : MonoBehaviour, IDamageable
{
    private SignalBus _signalBus;

    private PlayerEffects _playerEffects;
    

    [Inject]
    private void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    private void Awake()
    {
        _playerEffects = GetComponent<PlayerEffects>();
    }

    private void OnEnable()
    {
        _signalBus.Subscribe<OnPlayerCollide>(DisablePlayer);
    }
    
    public void ApplyDamage() => Death();

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Obstacle obstacle))
            Death();

        if (other.CompareTag("BattleTrigger"))
        {
            other.gameObject.SetActive(false);
            _signalBus.Fire(new OnBattleStarted());
        }

        if (other.TryGetComponent(out Chest chest))
        {
            other.gameObject.SetActive(false);
            _signalBus.Fire(new OnChestPickedUp());
        }
            
    }

    private void DisablePlayer() => gameObject.SetActive(false);

    private void Death()
    {
        _playerEffects.PlayDieExplosion();
            
        _signalBus.Fire(new OnPlayerCollide());
    }
    
    private void OnDisable()
    {
        _signalBus.Unsubscribe<OnPlayerCollide>(DisablePlayer);
    }
}