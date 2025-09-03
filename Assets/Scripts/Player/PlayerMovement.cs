
using DG.Tweening;
using UnityEngine;
using Zenject;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private UnitMovementConfig movementConfig;

    private bool _isMoving = false;

    private IController _controller;
    
    private Vector3 _direction;


    [Inject]
    private void Construct(IController controller)
    {
        _controller = controller;
    }

    private void Update()
    {
        if (_isMoving) return;
        
        _direction = _controller.GetDirection();
        
        if (_direction != Vector3.zero)
            Move(_direction);
    }

    private void Move(Vector3 direction)
    {
        _isMoving = true;

        Vector3 targetPos = transform.position + direction * movementConfig.JustDistance;
        
        Sequence seq = DOTween.Sequence();
        
        seq.Append(transform.DOJump(targetPos, movementConfig.JumpHeight, 1, movementConfig.JumpDuration)
            .SetEase(Ease.Linear)
            .SetLink(gameObject));
        
        seq.Join(transform.DOScale(new Vector3(movementConfig.StretchX, movementConfig.StretchY, movementConfig.StretchZ),
                movementConfig.JumpDuration / 2f)
            .SetLoops(2, LoopType.Yoyo)
            .SetLink(gameObject));

        seq.OnComplete(() =>
        {
            transform.localScale = Vector3.one;
            _isMoving = false;
        })
        .SetLink(gameObject);
    }
}