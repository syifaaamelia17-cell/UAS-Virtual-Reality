using UnityEngine;

public class SkyboxController : MonoBehaviour
{
    [SerializeField] private MeshRenderer sphereRenderer;
    [SerializeField] private Material skyboxMaterial;

    private void Awake()
    {
        if (sphereRenderer == null)
            sphereRenderer = GetComponent<MeshRenderer>();

        if (skyboxMaterial == null)
            skyboxMaterial = sphereRenderer.sharedMaterial;
    }

    public void SetPanorama(Texture2D panorama)
    {
        if (panorama == null) return;

        var mat = new Material(skyboxMaterial);
        mat.mainTexture = panorama;
        sphereRenderer.material = mat;
    }

    public void ApplyMaterial(Material mat)
    {
        if (mat != null)
            sphereRenderer.material = mat;
    }
}
