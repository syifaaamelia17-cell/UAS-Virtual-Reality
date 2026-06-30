using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private SkyboxController skyboxController;
    [SerializeField] private HotspotManager hotspotManager;
    [SerializeField] private TransitionManager transitionManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private AutoRotate autoRotate;
    [SerializeField] private AutoAdvance autoAdvance;

    [Header("Settings")]
    [SerializeField] private LocationData[] allLocations;
    [SerializeField] private int startingLocationIndex = 0;
    [SerializeField] private GameObject hotspotPrefab;
    [SerializeField] private float sphereRadius = 500f;

    private LocationData currentLocation;
    private int currentLocationIndex;
    private readonly List<Hotspot> activeHotspots = new List<Hotspot>();
    private bool isTransitioning;
    private GameObject sphereObject;

    public LocationData[] AllLocations => allLocations;
    public LocationData CurrentLocation => currentLocation;
    public bool IsTransitioning => isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private IEnumerator Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        if (allLocations == null || allLocations.Length == 0)
        {
            Debug.LogError("No locations assigned to SceneController!");
            yield break;
        }

        currentLocationIndex = startingLocationIndex;

        yield return transitionManager.FadeOut();

        LoadLocation(allLocations[currentLocationIndex]);

        yield return transitionManager.FadeIn();
    }

    public void SwitchToLocation(LocationData targetLocation)
    {
        if (isTransitioning || targetLocation == null) return;

        int index = System.Array.IndexOf(allLocations, targetLocation);
        if (index < 0)
        {
            Debug.LogWarning($"Location {targetLocation.name} not found in allLocations array!");
            return;
        }

        currentLocationIndex = index;
        StartCoroutine(TransitionToLocation(targetLocation));
    }

    public void SwitchToLocation(int index)
    {
        if (isTransitioning || index < 0 || index >= allLocations.Length) return;
        currentLocationIndex = index;
        StartCoroutine(TransitionToLocation(allLocations[index]));
    }

    private IEnumerator TransitionToLocation(LocationData target)
    {
        isTransitioning = true;

        autoRotate.ResetIdle();

        yield return transitionManager.FadeOut();

        LoadLocation(target);

        yield return transitionManager.FadeIn();

        isTransitioning = false;
    }

    private void LoadLocation(LocationData location)
    {
        currentLocation = location;

        skyboxController.SetPanorama(location.panoramaImage);

        RenderSettings.ambientLight = location.ambientLight;

        ClearHotspots();

        if (location.hotspots != null && location.hotspots.Length > 0)
            SpawnHotspots(location);

        if (uiManager != null)
            uiManager.OnLocationChanged(location, currentLocationIndex);

        if (autoAdvance != null)
            autoAdvance.ResetTimer();
    }

    private void ClearHotspots()
    {
        foreach (var hotspot in activeHotspots)
        {
            if (hotspot != null)
                Destroy(hotspot.gameObject);
        }
        activeHotspots.Clear();
        hotspotManager.ClearHotspots();
    }

    private void SpawnHotspots(LocationData location)
    {
        if (hotspotPrefab == null)
        {
            Debug.LogWarning("Hotspot prefab not assigned!");
            return;
        }

        foreach (var link in location.hotspots)
        {
            if (link.targetLocation == null) continue;

            Vector3 position = link.direction.normalized * sphereRadius * 0.95f;
            GameObject go = Instantiate(hotspotPrefab, position, Quaternion.identity, transform);

            Hotspot hotspot = go.GetComponent<Hotspot>();
            if (hotspot == null)
                hotspot = go.AddComponent<Hotspot>();

            var field = typeof(Hotspot).GetField("targetLocation",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
                field.SetValue(hotspot, link.targetLocation);

            go.transform.LookAt(Vector3.zero);

            activeHotspots.Add(hotspot);
        }
    }

    public bool CanGoPrevious()
    {
        return currentLocationIndex > 0;
    }

    public bool CanGoNext()
    {
        return currentLocationIndex < allLocations.Length - 1;
    }

    public void GoToPrevious()
    {
        if (CanGoPrevious())
            SwitchToLocation(currentLocationIndex - 1);
    }

    public void GoToNext()
    {
        if (CanGoNext())
            SwitchToLocation(currentLocationIndex + 1);
    }
}
