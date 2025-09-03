using UnityEngine;
using UnityEngine.Rendering;

public class Chest : MonoBehaviour
{
    [SerializeField] private Renderer lockRenderer;

    [SerializeField] private MeshRenderer[] chestDetailsRenderers;

    public void SetLockMaterial(Color color)
    {
        lockRenderer.material.color = color;

        for (int i = 0; i < chestDetailsRenderers.Length; i++)
            chestDetailsRenderers[i].shadowCastingMode = ShadowCastingMode.Off;
    }
}
