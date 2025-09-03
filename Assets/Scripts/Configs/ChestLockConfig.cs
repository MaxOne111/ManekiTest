using UnityEngine;

[CreateAssetMenu(menuName = "Configs/ChestLockConfig")]
public class ChestLockConfig : ScriptableObject
{
    [SerializeField] private int keysNeeded = 3;
    [SerializeField] private Color[] colors;

    public int KeysNeeded => keysNeeded;
    public Color[] Colors => colors;
    
}