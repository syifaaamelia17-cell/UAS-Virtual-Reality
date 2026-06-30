using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class HotspotManager : MonoBehaviour
{
    [SerializeField] private float maxRayDistance = 1000f;
    [SerializeField] private LayerMask hotspotLayer = -1;

    private Camera mainCamera;
    private Hotspot currentHoveredHotspot;

    public static bool IsPointerOverHotspot { get; private set; }

    private void Awake()
    {
        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            ClearHover();
            IsPointerOverHotspot = false;
            return;
        }

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);
        bool hitHotspot = false;

        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, hotspotLayer))
        {
            Hotspot hotspot = hit.collider.GetComponent<Hotspot>();
            if (hotspot != null && hotspot.isActiveAndEnabled)
            {
                IsPointerOverHotspot = true;
                if (currentHoveredHotspot != hotspot)
                {
                    ClearHover();
                    currentHoveredHotspot = hotspot;
                    currentHoveredHotspot.OnHoverEnter();
                }
                hitHotspot = true;

                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    SceneController.Instance.SwitchToLocation(hotspot.TargetLocation);
                    var adv = SceneController.Instance.GetComponent<AutoAdvance>();
                    if (adv != null) adv.ResetTimer();
                }
            }
        }

        if (!hitHotspot)
        {
            ClearHover();
            IsPointerOverHotspot = false;
        }
    }

    private void ClearHover()
    {
        if (currentHoveredHotspot != null)
        {
            currentHoveredHotspot.OnHoverExit();
            currentHoveredHotspot = null;
        }
    }

    public void ClearHotspots()
    {
        ClearHover();
    }
}
