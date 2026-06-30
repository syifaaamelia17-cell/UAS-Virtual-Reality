using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEngine.UI;
using System;
using System.IO;

public class SceneBuilder : EditorWindow
{
    [MenuItem("Monas Tour/Build Complete Scene %#m")]
    public static void BuildCompleteScene()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Stop play mode first!");
            return;
        }

        CleanupExisting();
        CreateScene();
        Debug.Log("Monas Tour scene built successfully! Check the Hierarchy.");
    }

    static void CleanupExisting()
    {
        GameObject existing = GameObject.Find("MonasTour_Root");
        if (existing != null) DestroyImmediate(existing);

        Camera cam = Camera.main;
        if (cam != null && cam.GetComponent<TourController>())
        {
            DestroyImmediate(cam.GetComponent<TourController>());
        }

        Light[] lights = FindObjectsByType<Light>(FindObjectsInactive.Include);
        foreach (var l in lights)
        {
            if (l != null && l.type == LightType.Directional)
                DestroyImmediate(l.gameObject);
        }
    }

    static void CreateScene()
    {
        GameObject root = new GameObject("MonasTour_Root");

        // --- Environment ---
        GameObject env = new GameObject("Environment");
        env.transform.SetParent(root.transform);
        var envBuilder = env.AddComponent<EnvironmentBuilder>();
        envBuilder.groundMaterial = CreateMaterial("Ground_Mat", new Color(0.4f, 0.55f, 0.25f));
        envBuilder.pathMaterial = CreateMaterial("Path_Mat", new Color(0.6f, 0.6f, 0.6f));
        envBuilder.BuildAll();

        // --- Monas ---
        GameObject monasGO = new GameObject("Monas");
        monasGO.transform.SetParent(root.transform);
        var monas = monasGO.AddComponent<MonasBuilder>();
        monas.baseMaterial = CreateMaterial("Base_Mat", new Color(0.25f, 0.25f, 0.25f), 0.6f, 0.3f);
        monas.obeliskMaterial = CreateMaterial("Obelisk_Mat", new Color(0.85f, 0.85f, 0.85f), 0.1f, 0.5f);
        monas.deckMaterial = CreateMaterial("Deck_Mat", new Color(0.5f, 0.5f, 0.5f), 0.4f, 0.3f);
        monas.flameMaterial = CreateMaterial("Flame_Mat", new Color(0.85f, 0.65f, 0.1f), 0.8f, 0.6f);
        monas.BuildMonas();

        // --- Props ---
        GameObject props = new GameObject("Props");
        props.transform.SetParent(root.transform);
        PlaceFountain(props);
        PlaceBenches(props);
        PlaceTrees(props);
        PlaceLamps(props);
        PlaceBushes(props);

        // --- Camera ---
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }
        cam.transform.position = new Vector3(-80, 12, -120);
        cam.transform.LookAt(new Vector3(0, 65, 0));
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 70;

        // --- Tour Controller ---
        var tour = cam.gameObject.AddComponent<TourController>();
        tour.tourCamera = cam;

        // --- UI ---
        var uiRefs = CreateUI(cam, tour);

        // Wire buttons to TourController
        tour.prevButton = uiRefs.prevButton.GetComponent<Button>();
        tour.nextButton = uiRefs.nextButton.GetComponent<Button>();
        tour.spotNameText = uiRefs.spotNameText;
        tour.spotDescText = uiRefs.spotDescText;

        // Wire spot buttons
        uiRefs.spot1Btn.GetComponent<Button>().onClick.AddListener(() => tour.GoToSpot(0));
        uiRefs.spot2Btn.GetComponent<Button>().onClick.AddListener(() => tour.GoToSpot(1));
        uiRefs.spot3Btn.GetComponent<Button>().onClick.AddListener(() => tour.GoToSpot(2));
        uiRefs.spot4Btn.GetComponent<Button>().onClick.AddListener(() => tour.GoToSpot(3));

        // --- Hotspots ---
        GameObject hotspotMonas = new GameObject("Hotspot_Monas");
        hotspotMonas.transform.SetParent(root.transform);
        var hs = hotspotMonas.AddComponent<Hotspot>();
        hs.title = "Monumen Nasional";
        hs.infoText = "Tugu Monas dibangun tahun 1961-1975.\nTinggi: 132 meter\nLidah api berlapis emas 35 kg.";
        hs.interactionRange = 30f;
        SphereCollider col = hotspotMonas.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 5f;
        hotspotMonas.transform.position = Vector3.zero;

        // Wire hotspot UI
        hs.infoPanel = uiRefs.hotspotPanel;
        hs.titleText = uiRefs.hotspotTitle;
        hs.infoTextComponent = uiRefs.hotspotDesc;
        hs.closeButton = uiRefs.hotspotCloseBtn.GetComponent<Button>();
        hs.promptText = uiRefs.hotspotPrompt;

        // --- Flame Particles (NOT child of Monas — MonasBuilder clears children) ---
        GameObject flameFX = new GameObject("FlameParticles");
        flameFX.transform.SetParent(root.transform);
        flameFX.transform.position = new Vector3(0, 120f, 0);
        flameFX.AddComponent<FlameParticleController>();

        // --- Lighting ---
        var sunGO = SetupLighting();
        sunGO.AddComponent<DayNightCycle>();

        // --- Volume (URP skybox & atmosphere) ---
        GameObject volumeGO = new GameObject("Global Volume");
        volumeGO.transform.SetParent(root.transform);
        var volume = volumeGO.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(
            "Assets/Settings/DefaultVolumeProfile.asset"
        );

        Selection.activeGameObject = root;
    }

    struct UIRefs
    {
        public GameObject prevButton;
        public GameObject nextButton;
        public Text spotNameText;
        public Text spotDescText;
        public GameObject spot1Btn;
        public GameObject spot2Btn;
        public GameObject spot3Btn;
        public GameObject spot4Btn;
        public GameObject hotspotPanel;
        public Text hotspotPrompt;
        public Text hotspotTitle;
        public Text hotspotDesc;
        public GameObject hotspotCloseBtn;
    }

    static UIRefs CreateUI(Camera cam, TourController tour)
    {
        Font defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (defaultFont == null) defaultFont = FindAnyObjectByType<Font>();
        System.Action<Text> assignFont = (t) => { if (defaultFont != null) t.font = defaultFont; };

        // --- EventSystem (required for UI input) ---
        if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var esGO = new GameObject("EventSystem");
            esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        GameObject canvasGO = new GameObject("TourCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // --- Spot name/desc (top center) ---
        var spotNameGO = new GameObject("SpotNameText", typeof(RectTransform));
        spotNameGO.transform.SetParent(canvasGO.transform, false);
        var spotNameText = spotNameGO.AddComponent<Text>();
        assignFont(spotNameText);
        spotNameText.text = "Pintu Masuk";
        spotNameText.fontSize = 28;
        spotNameText.fontStyle = FontStyle.Bold;
        spotNameText.color = Color.white;
        spotNameText.alignment = TextAnchor.UpperCenter;
        var nameRT = spotNameGO.GetComponent<RectTransform>();
        nameRT.anchorMin = new Vector2(0.3f, 0.85f);
        nameRT.anchorMax = new Vector2(0.7f, 0.95f);
        nameRT.sizeDelta = Vector2.zero;
        nameRT.anchoredPosition = Vector2.zero;

        var spotDescGO = new GameObject("SpotDescText", typeof(RectTransform));
        spotDescGO.transform.SetParent(canvasGO.transform, false);
        var spotDescText = spotDescGO.AddComponent<Text>();
        assignFont(spotDescText);
        spotDescText.text = "";
        spotDescText.fontSize = 16;
        spotDescText.color = new Color(0.85f, 0.85f, 0.85f);
        spotDescText.alignment = TextAnchor.UpperCenter;
        var descRT = spotDescGO.GetComponent<RectTransform>();
        descRT.anchorMin = new Vector2(0.2f, 0.78f);
        descRT.anchorMax = new Vector2(0.8f, 0.85f);
        descRT.sizeDelta = Vector2.zero;
        descRT.anchoredPosition = Vector2.zero;

        // --- Hotspot prompt text (shows when near Monas) ---
        var hotspotPromptGO = new GameObject("HotspotPrompt", typeof(RectTransform));
        hotspotPromptGO.transform.SetParent(canvasGO.transform, false);
        var promptRT = hotspotPromptGO.GetComponent<RectTransform>();
        promptRT.anchorMin = new Vector2(0.3f, 0.45f);
        promptRT.anchorMax = new Vector2(0.7f, 0.55f);
        promptRT.sizeDelta = Vector2.zero;
        promptRT.anchoredPosition = Vector2.zero;
        var promptTxt = hotspotPromptGO.AddComponent<Text>();
        assignFont(promptTxt);
        promptTxt.text = "Klik untuk info Monas";
        promptTxt.fontSize = 20;
        promptTxt.fontStyle = FontStyle.Bold;
        promptTxt.color = new Color(1, 1, 1, 0.9f);
        promptTxt.alignment = TextAnchor.MiddleCenter;
        promptTxt.supportRichText = false;
        hotspotPromptGO.SetActive(false);

        // --- Hotspot info panel ---
        var panel = new GameObject("HotspotInfoPanel", typeof(RectTransform));
        panel.transform.SetParent(canvasGO.transform, false);
        var panelRT = panel.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.1f, 0.05f);
        panelRT.anchorMax = new Vector2(0.5f, 0.3f);
        panelRT.sizeDelta = Vector2.zero;
        panelRT.anchoredPosition = Vector2.zero;
        var panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.7f);
        panel.SetActive(false);

        // Hotspot title
        var hTitleGO = new GameObject("HotspotTitle", typeof(RectTransform));
        hTitleGO.transform.SetParent(panel.transform, false);
        var hTitle = hTitleGO.AddComponent<Text>();
        assignFont(hTitle);
        hTitle.fontSize = 24;
        hTitle.fontStyle = FontStyle.Bold;
        hTitle.color = Color.white;
        hTitle.alignment = TextAnchor.MiddleCenter;
        var htRT = hTitleGO.GetComponent<RectTransform>();
        htRT.anchorMin = new Vector2(0, 0.7f);
        htRT.anchorMax = new Vector2(0.8f, 1);
        htRT.sizeDelta = Vector2.zero;
        htRT.anchoredPosition = Vector2.zero;

        // Close button inside hotspot panel
        var closeBtnGO = new GameObject("CloseButton", typeof(RectTransform));
        closeBtnGO.transform.SetParent(panel.transform, false);
        var closeRT = closeBtnGO.GetComponent<RectTransform>();
        closeRT.anchorMin = new Vector2(0.85f, 0.85f);
        closeRT.anchorMax = new Vector2(0.97f, 0.97f);
        closeRT.sizeDelta = new Vector2(30, 30);
        closeRT.anchoredPosition = Vector2.zero;
        var closeBg = closeBtnGO.AddComponent<Image>();
        closeBg.color = new Color(0.7f, 0.1f, 0.1f, 0.8f);
        var closeBtn = closeBtnGO.AddComponent<Button>();
        closeBtn.targetGraphic = closeBg;
        var closeTxtGO = new GameObject("CloseText", typeof(RectTransform));
        closeTxtGO.transform.SetParent(closeBtnGO.transform, false);
        var closeTxt = closeTxtGO.AddComponent<Text>();
        assignFont(closeTxt);
        closeTxt.text = "X";
        closeTxt.fontSize = 16;
        closeTxt.fontStyle = FontStyle.Bold;
        closeTxt.color = Color.white;
        closeTxt.alignment = TextAnchor.MiddleCenter;
        var ctRT = closeTxtGO.GetComponent<RectTransform>();
        ctRT.anchorMin = Vector2.zero;
        ctRT.anchorMax = Vector2.one;
        ctRT.sizeDelta = Vector2.zero;
        ctRT.anchoredPosition = Vector2.zero;

        // Hotspot description
        var hDescGO = new GameObject("HotspotDesc", typeof(RectTransform));
        hDescGO.transform.SetParent(panel.transform, false);
        var hDesc = hDescGO.AddComponent<Text>();
        assignFont(hDesc);
        hDesc.fontSize = 16;
        hDesc.color = new Color(0.85f, 0.85f, 0.85f);
        hDesc.alignment = TextAnchor.UpperCenter;
        var hdRT = hDescGO.GetComponent<RectTransform>();
        hdRT.anchorMin = new Vector2(0, 0);
        hdRT.anchorMax = new Vector2(1, 0.7f);
        hdRT.sizeDelta = Vector2.zero;
        hdRT.anchoredPosition = Vector2.zero;

        // Navigation buttons
        GameObject prevBtn = CreateButton(canvasGO, "PrevButton", "<", new Vector2(50, 50), new Vector2(0.05f, 0.5f), defaultFont);
        GameObject nextBtn = CreateButton(canvasGO, "NextButton", ">", new Vector2(50, 50), new Vector2(0.95f, 0.5f), defaultFont);

        GameObject spot1 = CreateButton(canvasGO, "Spot1", "Masuk", new Vector2(80, 30), new Vector2(0.2f, 0.9f), defaultFont);
        GameObject spot2 = CreateButton(canvasGO, "Spot2", "Pelataran", new Vector2(80, 30), new Vector2(0.35f, 0.9f), defaultFont);
        GameObject spot3 = CreateButton(canvasGO, "Spot3", "Bawah", new Vector2(80, 30), new Vector2(0.5f, 0.9f), defaultFont);
        GameObject spot4 = CreateButton(canvasGO, "Spot4", "Puncak", new Vector2(80, 30), new Vector2(0.65f, 0.9f), defaultFont);

        return new UIRefs
        {
            prevButton = prevBtn,
            nextButton = nextBtn,
            spotNameText = spotNameText,
            spotDescText = spotDescText,
            spot1Btn = spot1,
            spot2Btn = spot2,
            spot3Btn = spot3,
            spot4Btn = spot4,
            hotspotPanel = panel,
            hotspotTitle = hTitle,
            hotspotDesc = hDesc,
            hotspotCloseBtn = closeBtnGO,
            hotspotPrompt = promptTxt,
        };
    }

    static GameObject CreateButton(GameObject parent, string name, string label, Vector2 size, Vector2 anchor, Font font = null)
    {
        var btnGO = new GameObject(name, typeof(RectTransform));
        btnGO.transform.SetParent(parent.transform, false);
        var btnRT = btnGO.GetComponent<RectTransform>();
        btnRT.anchorMin = anchor;
        btnRT.anchorMax = anchor;
        btnRT.sizeDelta = size;
        btnRT.anchoredPosition = Vector2.zero;

        var bg = btnGO.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.3f, 0.5f, 0.8f);

        var btn = btnGO.AddComponent<Button>();
        btn.targetGraphic = bg;
        var colors = btn.colors;
        colors.highlightedColor = new Color(0.3f, 0.45f, 0.7f, 0.9f);
        colors.pressedColor = new Color(0.1f, 0.15f, 0.3f, 0.9f);
        btn.colors = colors;

        var txtGO = new GameObject("Text", typeof(RectTransform));
        txtGO.transform.SetParent(btnGO.transform, false);
        var txt = txtGO.AddComponent<Text>();
        if (font != null) txt.font = font;
        txt.text = label;
        txt.fontSize = 16;
        txt.fontStyle = FontStyle.Bold;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;

        var txtRT = txtGO.GetComponent<RectTransform>();
        txtRT.anchorMin = Vector2.zero;
        txtRT.anchorMax = Vector2.one;
        txtRT.offsetMin = Vector2.zero;
        txtRT.offsetMax = Vector2.zero;
        return btnGO;
    }

    static Material CreateMaterial(string name, Color color, float metallic = 0f, float smoothness = 0.5f)
    {
        string path = "Assets/MonasTour/Environment/Materials/" + name + ".mat";
        if (File.Exists(path)) return AssetDatabase.LoadAssetAtPath<Material>(path);

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = color;
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static void PlaceFountain(GameObject props)
    {
        GameObject fountainLoc = new GameObject("Fountain");
        fountainLoc.transform.SetParent(props.transform);
        fountainLoc.transform.position = new Vector3(40, 0, 40);

        GameObject baseRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseRing.name = "FountainBase";
        baseRing.transform.SetParent(fountainLoc.transform);
        baseRing.transform.localPosition = Vector3.zero;
        baseRing.transform.localScale = new Vector3(4f, 0.3f, 4f);
        var mat = CreateMaterial("Fountain_Mat", new Color(0.6f, 0.6f, 0.6f), 0.3f, 0.3f);
        baseRing.GetComponent<MeshRenderer>().material = mat;

        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pillar.name = "FountainPillar";
        pillar.transform.SetParent(fountainLoc.transform);
        pillar.transform.localPosition = new Vector3(0, 1.5f, 0);
        pillar.transform.localScale = new Vector3(0.5f, 1.5f, 0.5f);
        pillar.GetComponent<MeshRenderer>().material = mat;

        GameObject bowl = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bowl.name = "FountainBowl";
        bowl.transform.SetParent(fountainLoc.transform);
        bowl.transform.localPosition = new Vector3(0, 3f, 0);
        bowl.transform.localScale = new Vector3(1.5f, 0.3f, 1.5f);
        bowl.GetComponent<MeshRenderer>().material = mat;

        GameObject fountainLoc2 = new GameObject("Fountain2");
        fountainLoc2.transform.SetParent(props.transform);
        fountainLoc2.transform.position = new Vector3(-40, 0, -40);
        GameObject baseRing2 = Instantiate(baseRing, fountainLoc2.transform);
        baseRing2.transform.localPosition = Vector3.zero;
        GameObject pillar2 = Instantiate(pillar, fountainLoc2.transform);
        pillar2.transform.localPosition = new Vector3(0, 1.5f, 0);
        GameObject bowl2 = Instantiate(bowl, fountainLoc2.transform);
        bowl2.transform.localPosition = new Vector3(0, 3f, 0);
    }

    static void PlaceBenches(GameObject props)
    {
        Vector3[] benchPositions = {
            new Vector3(5, 0, 25), new Vector3(-5, 0, 25),
            new Vector3(25, 0, 5), new Vector3(25, 0, -5),
            new Vector3(-25, 0, 5), new Vector3(-25, 0, -5),
            new Vector3(5, 0, -25), new Vector3(-5, 0, -25),
        };

        for (int i = 0; i < benchPositions.Length; i++)
        {
            GameObject bench = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bench.name = "Bench_" + i;
            bench.transform.SetParent(props.transform);
            bench.transform.position = benchPositions[i];
            bench.transform.localScale = new Vector3(2f, 0.2f, 0.8f);
            var benchMat = CreateMaterial("Bench_Mat", new Color(0.45f, 0.3f, 0.15f), 0.1f, 0.2f);
            bench.GetComponent<MeshRenderer>().material = benchMat;

            GameObject leg1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leg1.name = "Leg1";
            leg1.transform.SetParent(bench.transform);
            leg1.transform.localPosition = new Vector3(-0.8f, -0.15f, -0.3f);
            leg1.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
            leg1.GetComponent<MeshRenderer>().material = benchMat;

            GameObject leg2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leg2.name = "Leg2";
            leg2.transform.SetParent(bench.transform);
            leg2.transform.localPosition = new Vector3(0.8f, -0.15f, -0.3f);
            leg2.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
            leg2.GetComponent<MeshRenderer>().material = benchMat;

            GameObject leg3 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leg3.name = "Leg3";
            leg3.transform.SetParent(bench.transform);
            leg3.transform.localPosition = new Vector3(-0.8f, -0.15f, 0.3f);
            leg3.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
            leg3.GetComponent<MeshRenderer>().material = benchMat;

            GameObject leg4 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leg4.name = "Leg4";
            leg4.transform.SetParent(bench.transform);
            leg4.transform.localPosition = new Vector3(0.8f, -0.15f, 0.3f);
            leg4.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
            leg4.GetComponent<MeshRenderer>().material = benchMat;
        }
    }

    static void PlaceTrees(GameObject props)
    {
        var trunkMat = CreateMaterial("TreeTrunk_Mat", new Color(0.4f, 0.25f, 0.1f));
        var leafMat1 = CreateMaterial("TreeLeaf_Mat1", new Color(0.1f, 0.5f, 0.08f));
        var leafMat2 = CreateMaterial("TreeLeaf_Mat2", new Color(0.15f, 0.55f, 0.12f));
        var leafMat3 = CreateMaterial("TreeLeaf_Mat3", new Color(0.08f, 0.4f, 0.06f));
        var leafMat4 = CreateMaterial("TreeLeaf_Mat4", new Color(0.2f, 0.6f, 0.1f));
        var leafMats = new[] { leafMat1, leafMat2, leafMat3, leafMat4 };
        var posList = new System.Collections.Generic.List<Vector3>();
        System.Random rng = new System.Random(42);

        for (int i = 0; i < 140; i++)
        {
            float angle = (float)(rng.NextDouble() * Mathf.PI * 2);
            float radius;
            if (i < 30)
                radius = (float)(rng.NextDouble() * 30 + 18);
            else if (i < 80)
                radius = (float)(rng.NextDouble() * 60 + 40);
            else
                radius = (float)(rng.NextDouble() * 120 + 80);
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            if (Mathf.Abs(x) < 20 && Mathf.Abs(z) < 20) continue;
            if (Mathf.Abs(x) < 8 || Mathf.Abs(z) < 8) continue;
            if (posList.Exists(p => Vector3.Distance(p, new Vector3(x, 0, z)) < 8)) continue;
            posList.Add(new Vector3(x, 0, z));

            float scale = (float)(rng.NextDouble() * 0.6 + 0.7);
            int type = rng.Next(3);
            var leafMat = leafMats[rng.Next(leafMats.Length)];

            if (type == 0)
            {
                float trunkH = 1.5f * scale;
                float trunkR = 0.25f * scale;
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Tree_" + i;
                trunk.transform.SetParent(props.transform);
                trunk.transform.localPosition = new Vector3(x, trunkH, z);
                trunk.transform.localScale = new Vector3(trunkR, trunkH, trunkR);
                trunk.GetComponent<MeshRenderer>().material = trunkMat;
                trunk.isStatic = true;

                var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                canopy.name = "Canopy_" + i;
                canopy.transform.SetParent(trunk.transform);
                canopy.transform.localPosition = new Vector3(0, trunkH + scale * 0.5f, 0);
                canopy.transform.localScale = new Vector3(2.5f * scale, 1.8f * scale, 2.5f * scale);
                canopy.GetComponent<MeshRenderer>().material = leafMat;
                canopy.isStatic = true;
            }
            else if (type == 1)
            {
                float trunkH = 2f * scale;
                float trunkR = 0.18f * scale;
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "TreeTall_" + i;
                trunk.transform.SetParent(props.transform);
                trunk.transform.localPosition = new Vector3(x, trunkH, z);
                trunk.transform.localScale = new Vector3(trunkR, trunkH, trunkR);
                trunk.GetComponent<MeshRenderer>().material = trunkMat;
                trunk.isStatic = true;

                float s = scale * 0.8f;
                for (int t = 0; t < 3; t++)
                {
                    var tier = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    tier.name = "Tier_" + i + "_" + t;
                    tier.transform.SetParent(trunk.transform);
                    float yOff = trunkH + t * 1.2f * s + 0.5f * s;
                    tier.transform.localPosition = new Vector3(0, yOff, 0);
                    float ts = Mathf.Lerp(2f, 1f, t / 2f) * s;
                    tier.transform.localScale = new Vector3(ts, ts * 0.6f, ts);
                    tier.GetComponent<MeshRenderer>().material = leafMat;
                    tier.isStatic = true;
                }
            }
            else
            {
                float trunkH = 1f * scale;
                float trunkR = 0.3f * scale;
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "TreeWide_" + i;
                trunk.transform.SetParent(props.transform);
                trunk.transform.localPosition = new Vector3(x, trunkH, z);
                trunk.transform.localScale = new Vector3(trunkR, trunkH, trunkR);
                trunk.GetComponent<MeshRenderer>().material = trunkMat;
                trunk.isStatic = true;

                var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                canopy.name = "CanopyWide_" + i;
                canopy.transform.SetParent(trunk.transform);
                canopy.transform.localPosition = new Vector3(0, trunkH + scale * 0.3f, 0);
                canopy.transform.localScale = new Vector3(3.5f * scale, 1.2f * scale, 3.5f * scale);
                canopy.GetComponent<MeshRenderer>().material = leafMat;
                canopy.isStatic = true;
            }
        }
    }

    static void PlaceLamps(GameObject props)
    {
        var lampMat = CreateMaterial("Lamp_Mat", new Color(0.2f, 0.2f, 0.2f), 0.5f, 0.4f);
        var lightMat = CreateMaterial("LampLight_Mat", new Color(1f, 0.95f, 0.7f), 0f, 0.8f);
        float[] distances = { 40, 80, 120, 160 };
        int id = 0;

        foreach (float d in distances)
        {
            foreach (float sign in new[] { -1f, 1f })
            {
                foreach (float sign2 in new[] { -1f, 1f })
                {
                    float x = sign * (Mathf.Abs(d) < 0.1f ? 0f : d);
                    float z = sign2 * (Mathf.Abs(d) < 0.1f ? 0f : d);
                    if (Mathf.Abs(x) < 5 && Mathf.Abs(z) < 5) continue;

                    var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    pole.name = "Lamp_" + id++;
                    pole.transform.SetParent(props.transform);
                    pole.transform.localPosition = new Vector3(x, 2f, z);
                    pole.transform.localScale = new Vector3(0.15f, 2f, 0.15f);
                    pole.GetComponent<MeshRenderer>().material = lampMat;

                    var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    bulb.name = "Bulb_" + id;
                    bulb.transform.SetParent(pole.transform);
                    bulb.transform.localPosition = new Vector3(0, 2.5f, 0);
                    bulb.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    bulb.GetComponent<MeshRenderer>().material = lightMat;
                }
            }
        }
    }

    static void PlaceBushes(GameObject props)
    {
        var bushMat1 = CreateMaterial("Bush_Mat1", new Color(0.08f, 0.4f, 0.06f));
        var bushMat2 = CreateMaterial("Bush_Mat2", new Color(0.12f, 0.48f, 0.09f));
        var bushMat3 = CreateMaterial("Bush_Mat3", new Color(0.15f, 0.35f, 0.05f));
        var bushMats = new[] { bushMat1, bushMat2, bushMat3 };
        System.Random rng = new System.Random(123);
        int id = 0;

        for (int i = 0; i < 80; i++)
        {
            float angle = (float)(rng.NextDouble() * Mathf.PI * 2);
            float radius;
            if (i < 30)
                radius = (float)(rng.NextDouble() * 40 + 15);
            else
                radius = (float)(rng.NextDouble() * 120 + 35);
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            if (Mathf.Abs(x) < 12 && Mathf.Abs(z) < 12) continue;
            if (Mathf.Abs(x) < 4 || Mathf.Abs(z) < 4) continue;

            var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bush.name = "Bush_" + id++;
            bush.transform.SetParent(props.transform);
            float s = (float)(rng.NextDouble() * 0.7 + 0.3);
            bush.transform.localPosition = new Vector3(x, s * 0.5f, z);
            bush.transform.localScale = new Vector3(s, s * 0.5f, s);
            bush.GetComponent<MeshRenderer>().material = bushMats[rng.Next(bushMats.Length)];
            bush.isStatic = true;
        }

        var flowerMat1 = CreateMaterial("Flower_Mat1", new Color(1f, 0.2f, 0.2f));
        var flowerMat2 = CreateMaterial("Flower_Mat2", new Color(1f, 0.9f, 0.1f));
        var flowerMat3 = CreateMaterial("Flower_Mat3", new Color(0.9f, 0.3f, 0.8f));
        var flowerMat4 = CreateMaterial("Flower_Mat4", new Color(1f, 0.6f, 0.1f));
        var flowerMats = new[] { flowerMat1, flowerMat2, flowerMat3, flowerMat4 };

        for (int i = 0; i < 40; i++)
        {
            float angle = (float)(rng.NextDouble() * Mathf.PI * 2);
            float radius = (float)(rng.NextDouble() * 60 + 15);
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            if (Mathf.Abs(x) < 15 && Mathf.Abs(z) < 15) continue;
            if (Mathf.Abs(x) < 5 || Mathf.Abs(z) < 5) continue;

            var flower = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flower.name = "Flower_" + i;
            flower.transform.SetParent(props.transform);
            flower.transform.localPosition = new Vector3(x, 0.08f, z);
            float fs = (float)(rng.NextDouble() * 0.2 + 0.1);
            flower.transform.localScale = new Vector3(fs, fs * 0.5f, fs);
            flower.GetComponent<MeshRenderer>().material = flowerMats[rng.Next(flowerMats.Length)];
            flower.isStatic = true;
        }
    }

    static GameObject SetupLighting()
    {
        GameObject lightGO = new GameObject("Directional Light");
        Light light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
        light.intensity = 1.2f;
        light.shadows = LightShadows.Soft;
        light.color = new Color(1f, 0.95f, 0.85f);
        return lightGO;
    }
}
