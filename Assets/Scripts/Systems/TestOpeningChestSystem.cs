using DG.Tweening;
using UnityEngine;

public class TestOpeningChestSystem : MonoBehaviour
{
    [SerializeField] private Transform chest;
    [SerializeField] private Transform chestPosition;


    private void Start()
    {
        MoveChestToCamera();
    }
    
    private void MoveChestToCamera()
    {
        chest.DOMove(chestPosition.position, 0.5f);
    }
}