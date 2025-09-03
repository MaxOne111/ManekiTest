using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class KeyItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private Color _color;
    
    private Vector3 _startPos;
    public Action<KeyItem> OnDropped;
    
    public Color Color => _color;

    public void SetColor(Color color)
    {
        _color = color;
        GetComponent<UnityEngine.UI.Image>().color = _color;
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        _startPos = transform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        OnDropped?.Invoke(this);
    }

    public void ResetPosition()
    {
        transform.position = _startPos;
    }
}