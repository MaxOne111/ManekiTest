using UnityEngine;

[CreateAssetMenu(menuName = "Configs/UnitMovementConfig")]
public class UnitMovementConfig : ScriptableObject
{
    [Header("Jump Settings")]
    [SerializeField] private float jumpDistance = 1f;
    [SerializeField] private float jumpHeight = 1f;
    [SerializeField] private float jumpDuration = 0.5f;

    [Header("Squash & Stretch")]
    [SerializeField] private float stretchX = 0.7f;
    [SerializeField] private float stretchY = 1.3f;
    [SerializeField] private float stretchZ = 0.7f;

    public float JustDistance => jumpDistance;
    public float JumpHeight => jumpHeight;
    public float JumpDuration => jumpDuration;
    
    public float StretchX => stretchX;
    public float StretchY => stretchY;
    public float StretchZ => stretchZ;
}