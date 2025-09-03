using UnityEngine;

public class SwipeController : IController
{
    private Vector2 _startPos;
    private readonly float _minSwipeDist = 50f;

    
    public Vector3 GetDirection()
    {
        if (Input.touchCount == 0)
            return Vector3.zero;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
            _startPos = touch.position;
        
        else if (touch.phase == TouchPhase.Ended)
        {
            Vector2 delta = touch.position - _startPos;
            
            if (delta.magnitude > _minSwipeDist)
            {
                if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                    return delta.x > 0 ? Vector3.right : Vector3.left;
                
                return delta.y > 0 ? Vector3.forward : Vector3.back;
            }
            
            return Vector3.forward;
        }

        return Vector3.zero;
    }
}