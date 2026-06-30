using UnityEngine;
using UnityEditor;

public class MonasTourSetup : EditorWindow
{
    [MenuItem("Monas Tour/Setup Scene")]
    static void SetupScene()
    {
        CreateScene();
    }

    [MenuItem("Monas Tour/Build Tour")]
    static void BuildTour()
    {
        CreateScene();
    }

    static void CreateScene()
    {
        GameObject root = new GameObject("MonasTour_Root");

        GameObject env = new GameObject("Environment");
        env.transform.SetParent(root.transform);
        var envBuilder = env.AddComponent<EnvironmentBuilder>();

        GameObject monas = new GameObject("Monas");
        monas.transform.SetParent(root.transform);
        var monasBuilder = monas.AddComponent<MonasBuilder>();

        Material gray = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        gray.color = new Color(0.7f, 0.7f, 0.7f);

        Material darkGray = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        darkGray.color = new Color(0.3f, 0.3f, 0.3f);

        Material gold = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        gold.color = new Color(0.85f, 0.65f, 0.1f);
        gold.SetFloat("_Metallic", 0.8f);
        gold.SetFloat("_Smoothness", 0.6f);

        Material white = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        white.color = new Color(0.9f, 0.9f, 0.9f);

        monasBuilder.baseMaterial = darkGray;
        monasBuilder.obeliskMaterial = white;
        monasBuilder.deckMaterial = gray;
        monasBuilder.flameMaterial = gold;

        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }

        var tour = cam.gameObject.AddComponent<TourController>();
        tour.tourCamera = cam;

        var canvasObj = CreateUI(cam);

        Debug.Log("Monas Tour setup complete!");
    }

    static GameObject CreateUI(Camera cam)
    {
        GameObject canvasObj = new GameObject("TourCanvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        return canvasObj;
    }
}
