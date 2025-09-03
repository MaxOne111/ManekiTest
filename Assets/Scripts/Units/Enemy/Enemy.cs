using System;
using DG.Tweening;
using UnityEngine;
using Zenject;

public class Enemy : Unit
{
    [SerializeField] private float rotationSpeed = 5f;
    
    private EnemyCollider _enemyCollider;
    
    private EnemyShooting _enemyShooting;
    
    private bool _attackMode;

    
    [Inject]
    private void Construct([Inject(Id = ZenID.Player)] Transform target)
    {
        _target = target;
    }

    protected override void Awake()
    {
        base.Awake();
        
        _enemyCollider = GetComponent<EnemyCollider>();
        
        _enemyShooting = GetComponent<EnemyShooting>();
    }

    protected override void Start()
    {
        JumpLoop();
    }
    
    public void Initialize(Action<Enemy> callback)
    {
        _enemyCollider.Initialize(callback, this);
    }

    private void Update()
    {
        if (_attackMode)
            LookAtTarget();
    }

    private void LookAtTarget()
    {
        Vector3 direction = _target.position - _transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            _transform.rotation = Quaternion.Lerp(_transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    protected override void JumpLoop()
    {
        if (isJumping) return;
        isJumping = true;

        Vector3 dir = Vector3.zero;

        if (!_attackMode && _target != null)
            dir = (_target.position - _transform.position).normalized;

        Vector3 step = _transform.position + dir * movementConfig.JustDistance;

        Sequence seq = DOTween.Sequence();

        seq.Append(transform.DOJump(step, movementConfig.JumpHeight, 1, movementConfig.JumpDuration)
            .SetEase(Ease.Linear)
            .SetLink(gameObject));
        
        seq.Join(transform.DOScale(new Vector3(movementConfig.StretchX, movementConfig.StretchY, movementConfig.StretchZ),
                movementConfig.JumpDuration / 2f)
            .SetLoops(2, LoopType.Yoyo)
            .SetLink(gameObject));
        
        seq.OnComplete(() =>
        {
            _transform.localScale = defaultScale;
            isJumping = false;

            if(_attackMode)
                _enemyShooting.Shoot();
            
            JumpLoop();
        }).SetLink(gameObject);
    }

    public void EnableAttackMode() => _attackMode = true;
}