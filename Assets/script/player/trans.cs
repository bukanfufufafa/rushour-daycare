using UnityEngine;

public class GhostObject : MonoBehaviour
{
    [Range(0f, 1f)]
    public float transparency = 0.5f; // 0 = invisible, 1 = solid
    private Material ghostMaterial;
    private Color originalColor;

    void Start()
    {
        // Ambil material asli
        ghostMaterial = GetComponent<Renderer>().material;
        originalColor = ghostMaterial.color;

        // Aktifkan mode transparan
        SetMaterialToTransparent();
    }

    void Update()
    {
        // Atur nilai alpha tiap frame
        Color newColor = originalColor;
        newColor.a = transparency;
        ghostMaterial.color = newColor;
    }

    private void SetMaterialToTransparent()
    {
        // Ubah render mode ke transparent (biar bisa tembus pandang)
        ghostMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        ghostMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        ghostMaterial.SetInt("_ZWrite", 0);
        ghostMaterial.DisableKeyword("_ALPHATEST_ON");
        ghostMaterial.EnableKeyword("_ALPHABLEND_ON");
        ghostMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        ghostMaterial.renderQueue = 3000;
    }
}
