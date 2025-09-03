using DG.Tweening;
using UnityEngine;

public abstract class Unit : MonoBehaviour
{
    [SerializeField] protected UnitMovementConfig movementConfig;

    protected Transform _target;
    
    protected Vector3 defaultScale;
    
    protected bool isJumping;

    protected Transform _transform;

    
    protected abstract void JumpLoop();

    protected virtual void Awake()
    {
        _transform = transform;
        
        defaultScale = transform.localScale;
    }

    protected virtual void Start() { }
}