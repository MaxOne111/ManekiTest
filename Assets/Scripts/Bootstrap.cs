using DG.Tweening;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    private void Awake()
    {
        DOTween.SetTweensCapacity(1250, 500);
    }
}