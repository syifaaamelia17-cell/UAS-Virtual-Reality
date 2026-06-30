using UnityEngine;

public class SceneSetup : MonoBehaviour
{
    [Header("References")]
    public MonasBuilder monasPrefab;
    public EnvironmentBuilder envPrefab;
    public TourController tourController;
    public Material[] monasMaterials;

    [Header("Monas Position")]
    public Vector3 monasPosition = Vector3.zero;

    void Start()
    {
        BuildEnvironment();
        BuildMonas();
        SetupTour();
    }

    void BuildEnvironment()
    {
        if (envPrefab == null)
        {
            GameObject envObj = new GameObject("Environment");
            envPrefab = envObj.AddComponent<EnvironmentBuilder>();
        }
        else
        {
            Instantiate(envPrefab, transform);
        }
    }

    void BuildMonas()
    {
        GameObject monasObj;

        if (monasPrefab != null)
        {
            monasObj = Instantiate(monasPrefab.gameObject, transform);
        }
        else
        {
            monasObj = new GameObject("Monas");
            var builder = monasObj.AddComponent<MonasBuilder>();
            if (monasMaterials != null && monasMaterials.Length >= 4)
            {
                builder.baseMaterial = monasMaterials[0];
                builder.obeliskMaterial = monasMaterials[1];
                builder.deckMaterial = monasMaterials[2];
                builder.flameMaterial = monasMaterials[3];
            }
        }

        monasObj.transform.position = monasPosition;
    }

    void SetupTour()
    {
        if (tourController == null)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("TourCamera");
                cam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }

            tourController = cam.gameObject.AddComponent<TourController>();
            tourController.tourCamera = cam;
        }
    }

    public void SetSpotPosition(int index, Vector3 pos, Vector3 lookAt)
    {
        if (tourController != null && index < tourController.spots.Count)
        {
            tourController.spots[index].cameraPosition = pos;
            tourController.spots[index].lookAtTarget = lookAt;
        }
    }
}
