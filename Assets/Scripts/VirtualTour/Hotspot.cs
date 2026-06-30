using UnityEngine;

public class Hotspot : MonoBehaviour
{
    [SerializeField] private LocationData targetLocation;
    [SerializeField] private string hotspotLabel;
    [SerializeField] private float hoverScaleMultiplier = 1.3f;
    [SerializeField] private Color hoverColor = Color.cyan;

    private MeshRenderer meshRenderer;
    private Color originalColor;
    private Vector3 originalScale;

    public LocationData TargetLocation => targetLocation;
    public string Label => string.IsNullOrEmpty(hotspotLabel) ? targetLocation?.locationName : hotspotLabel;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null && meshRenderer.sharedMaterial != null)
            originalColor = meshRenderer.sharedMaterial.color;
        originalScale = transform.localScale;
    }

    public void OnHoverEnter()
    {
        if (meshRenderer != null)
            meshRenderer.material.color = hoverColor;
        transform.localScale = originalScale * hoverScaleMultiplier;
    }

    public void OnHoverExit()
    {
        if (meshRenderer != null)
            meshRenderer.material.color = originalColor;
        transform.localScale = originalScale;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, 0.5f);
    }
}
