using System;
using UnityEngine;
using DG.Tweening;

public class Obstacle : Unit
{
    private float _jumpDistance;
    private float _jumpDuration;
    private float _jumpHeight;

    private bool _isJumping;
    private Vector3 _defaultScale;
    
    private float _distanceToTarget = 0.5f;

    public void Initialize(Transform target, RoadConfig config)
    {
        _target = target;

        _jumpDistance = config.JumpDistance;
        _jumpDuration = config.JumpDuration;
        _jumpHeight = config.JumpHeight;

        _defaultScale = transform.localScale;

        JumpLoop();
    }

    protected override void JumpLoop()
    {
        if (_isJumping) return;
        _isJumping = true;

        Vector3 dir = (_target.position - _transform.position).normalized;
        Vector3 step = _transform.position + dir * _jumpDistance;

        Sequence seq = DOTween.Sequence();
        
        seq.Append(_transform.DOJump(step, _jumpHeight, 1, _jumpDuration)
            .SetEase(Ease.Linear)
            .SetLink(gameObject));
        
        seq.Join(transform.DOScale(new Vector3(
                    movementConfig.StretchX, 
                    movementConfig.StretchY, 
                    movementConfig.StretchZ),
                _jumpDuration / 2f)
            .SetLoops(2, LoopType.Yoyo)
            .SetLink(gameObject));
        
        seq.OnComplete(() =>
        {
            _transform.localScale = _defaultScale;
            _isJumping = false;

            if (Vector3.Distance(_transform.position, _target.position) < _distanceToTarget)
                Destroy(gameObject);
            
            else
                JumpLoop();
        })
        .SetLink(gameObject);
    }
    
}