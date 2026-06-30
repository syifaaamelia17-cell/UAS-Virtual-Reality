using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.IO;
using System.Reflection;

public static class SetupVirtualTour
{
    static BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;

    [MenuItem("Tools/Setup Virtual Tour")]
    public static void Setup()
    {
        try
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            ClearScene();

            CreateFolders();
            ConfigureTextureImport();
            AssetDatabase.Refresh();
            Material skyMat = CreateSkyMaterial();
            GameObject hotspotPrefab = CreateHotspotPrefab();
            var loadedLocations = CreateLocationDataAssets();
            SetupScene(skyMat, hotspotPrefab, loadedLocations);
            LinkHotspots(loadedLocations);

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/Scenes/SampleScene.unity");
            Debug.Log("=== VIRTUAL TOUR SETUP COMPLETE ===");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Setup failed: {e.Message}\n{e.StackTrace}");
        }
    }

    static void ClearScene()
    {
        var scene = SceneManager.GetActiveScene();
        var roots = new System.Collections.Generic.List<GameObject>();
        scene.GetRootGameObjects(roots);
        foreach (var go in roots)
        {
            if (go != null && go.name != "SceneRoots")
                Object.DestroyImmediate(go);
        }
    }

    // ========== FOLDERS ==========

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    static void CreateFolders()
    {
        EnsureFolder("Assets/Materials");
        EnsureFolder("Assets/Prefabs/VirtualTour");
    }

    // ========== TEXTURE IMPORT ==========

    static void ConfigureTextureImport()
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Textures/360Images" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) continue;
            imp.textureType = TextureImporterType.Default;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.maxTextureSize = 8192;
            imp.sRGBTexture = true;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
        }
    }

    // ========== MATERIAL ==========

    static Material CreateSkyMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Texture");

        Material mat = new Material(shader);
        mat.name = "SkySphereMat";
        mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/360Images/Gerbang utama.jpeg");
        mat.SetFloat("_Cull", 0f);
        AssetDatabase.CreateAsset(mat, "Assets/Materials/SkySphereMat.mat");
        return mat;
    }

    // ========== LOCATION BUTTON PREFAB ==========

    static GameObject CreateLocationButtonPrefab()
    {
        GameObject btnObj = new GameObject("LocationButton", typeof(RectTransform));
        Image img = btnObj.AddComponent<Image>();
        img.color = Color.white;
        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(260, 50);

        GameObject iconObj = new GameObject("Icon", typeof(RectTransform));
        iconObj.transform.SetParent(btnObj.transform);
        Image iconImg = iconObj.AddComponent<Image>();
        iconImg.color = Color.clear;
        RectTransform iconRt = iconObj.GetComponent<RectTransform>();
        iconRt.anchorMin = new Vector2(0, 0.5f);
        iconRt.anchorMax = new Vector2(0, 0.5f);
        iconRt.pivot = new Vector2(0.5f, 0.5f);
        iconRt.sizeDelta = new Vector2(36, 36);
        iconRt.anchoredPosition = new Vector2(26, 0);

        GameObject labelObj = new GameObject("Label", typeof(RectTransform));
        labelObj.transform.SetParent(btnObj.transform);
        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = "Location";
        labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        labelText.fontSize = 16;
        labelText.color = Color.white;
        labelText.alignment = TextAnchor.MiddleLeft;
        RectTransform labelRt = labelObj.GetComponent<RectTransform>();
        labelRt.anchorMin = new Vector2(0, 0);
        labelRt.anchorMax = new Vector2(1, 1);
        labelRt.pivot = new Vector2(0.5f, 0.5f);
        labelRt.offsetMin = new Vector2(52, 4);
        labelRt.offsetMax = new Vector2(-8, -4);

        string path = "Assets/Prefabs/VirtualTour/LocationButton.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(btnObj, path);
        Object.DestroyImmediate(btnObj);
        return prefab;
    }

    // ========== HOTSPOT PREFAB ==========

    static GameObject CreateHotspotPrefab()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Hotspot";
        go.transform.localScale = Vector3.one * 60f;
        SphereCollider col = go.GetComponent<SphereCollider>();
        col.radius = 0.5f;
        col.isTrigger = false;
        go.AddComponent<Hotspot>();

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color"));
        mat.color = new Color(1f, 0.84f, 0f);
        mat.SetFloat("_Cull", 0f);
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;

        string path = "Assets/Prefabs/VirtualTour/Hotspot.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    // ========== LOCATION DATA ASSETS ==========

    static LocationData[] CreateLocationDataAssets()
    {
        var locs = new[]
        {
            new { File = "Gerbang utama.jpeg", Name = "Gerbang Utama Monas", Desc = "Gerbang utama masuk kawasan Monumen Nasional. Pintu selamat datang bagi pengunjung yang ingin menikmati ikon kebanggaan Indonesia." },
            new { File = "Pintu masuk.jpeg", Name = "Pintu Masuk", Desc = "Area setelah melewati gerbang utama Monas. Gerbang menuju kawasan wisata sejarah dan budaya." },
            new { File = "Pelataran parkir.jpeg", Name = "Pelataran Parkir", Desc = "Area parkir pengunjung di kawasan Monas. Tempat memulai perjalanan menuju monumen kebanggaan bangsa." },
            new { File = "halaman dekat parkir.jpeg", Name = "Halaman Parkir", Desc = "Halaman luas di sekitar area parkir Monas. Area terbuka dengan suasana khas Jakarta." },
            new { File = "pedagang.jpeg", Name = "Area Pedagang", Desc = "Kawasan pedagang kaki lima di sekitar Monas. Berbagai jajanan dan souvenir khas Jakarta tersedia di sini." },
            new { File = "gerbang ke monas.jpeg", Name = "Gerbang ke Monas", Desc = "Pintu masuk menuju area inti Monumen Nasional. Jalan menuju pelataran dan museum bersejarah." },
            new { File = "pelataran monas.jpeg", Name = "Pelataran Monas", Desc = "Pelataran luas di kaki Monumen Nasional. Tempat bersantai sambil menikmati megahnya tugu Monas." },
            new { File = "museum_bersejarah.jpg", Name = "Museum Bersejarah", Desc = "Museum di dalam Monas yang menyimpan koleksi bersejarah perjuangan bangsa Indonesia. Menampilkan diorama dan artefak dari masa kemerdekaan." },
            new { File = "puncak_monas.jpg", Name = "Puncak Monas", Desc = "Puncak Monumen Nasional dengan pemandangan 360 derajat kota Jakarta. Viewing deck tertinggi yang menampilkan panorama ibu kota yang menakjubkan." }
        };

        var result = new System.Collections.Generic.List<LocationData>();
        foreach (var loc in locs)
        {
            LocationData data = ScriptableObject.CreateInstance<LocationData>();
            data.name = loc.Name;
            data.locationName = loc.Name;
            data.description = loc.Desc;
            data.panoramaImage = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Textures/360Images/{loc.File}");
            data.ambientLight = Color.gray;
            AssetDatabase.CreateAsset(data, $"Assets/Resources/Locations/{loc.Name}.asset");
            result.Add(data);
        }
        AssetDatabase.SaveAssets();
        return result.ToArray();
    }

    // ========== HOTSPOT LINKS ==========

    static LocationData FindLoc(LocationData[] all, string name)
    {
        foreach (var l in all)
            if (l.locationName.StartsWith(name)) return l;
        Debug.LogWarning($"Location not found: {name}");
        return null;
    }

    static void LinkHotspots(LocationData[] all)
    {
        if (all.Length < 2) return;

        var gerbangUtama  = FindLoc(all, "Gerbang Utama Monas");
        var pintuMasuk    = FindLoc(all, "Pintu Masuk");
        var parkir        = FindLoc(all, "Pelataran Parkir");
        var hlmParkir     = FindLoc(all, "Halaman Parkir");
        var pedagang      = FindLoc(all, "Area Pedagang");
        var gerbangMonas  = FindLoc(all, "Gerbang ke Monas");
        var pelataran     = FindLoc(all, "Pelataran Monas");
        var museum        = FindLoc(all, "Museum Bersejarah");
        var puncak        = FindLoc(all, "Puncak Monas");

        if (gerbangUtama == null || pintuMasuk == null || parkir == null ||
            hlmParkir == null || pedagang == null || gerbangMonas == null ||
            pelataran == null || museum == null || puncak == null) return;

        // Gerbang Utama <-> Pintu Masuk
        SetHotspot(gerbangUtama, pintuMasuk, new Vector3(0, 0, 1), "Masuk");
        SetHotspot(pintuMasuk, gerbangUtama, new Vector3(0, -0.1f, -1), "Gerbang Utama");

        // Pintu Masuk -> Parkir, Gerbang Monas
        SetHotspot(pintuMasuk, parkir, new Vector3(-0.7f, -0.2f, 0.7f), "Parkir");
        SetHotspot(pintuMasuk, gerbangMonas, new Vector3(0.7f, -0.1f, 0.7f), "Gerbang Monas");

        // Parkir <-> Pintu Masuk, Halaman Parkir
        SetHotspot(parkir, pintuMasuk, new Vector3(0.7f, 0, -0.7f), "Pintu Masuk");
        SetHotspot(parkir, hlmParkir, new Vector3(0, 0, 1), "Halaman Parkir");

        // Halaman Parkir <-> Parkir, Pedagang
        SetHotspot(hlmParkir, parkir, new Vector3(0, 0, -1), "Parkir");
        SetHotspot(hlmParkir, pedagang, new Vector3(0.7f, 0, 0.7f), "Pedagang");

        // Pedagang <-> Halaman Parkir, Gerbang Monas
        SetHotspot(pedagang, hlmParkir, new Vector3(-0.7f, 0, -0.7f), "Halaman Parkir");
        SetHotspot(pedagang, gerbangMonas, new Vector3(0.7f, 0, 0.7f), "Gerbang Monas");

        // Gerbang Monas <-> Pintu Masuk, Pedagang, Pelataran
        SetHotspot(gerbangMonas, pintuMasuk, new Vector3(-0.7f, 0, -0.7f), "Pintu Masuk");
        SetHotspot(gerbangMonas, pedagang, new Vector3(-0.7f, 0, 0.7f), "Pedagang");
        SetHotspot(gerbangMonas, pelataran, new Vector3(0.7f, 0, 0.7f), "Pelataran");

        // Pelataran <-> Gerbang Monas, Museum, Puncak
        SetHotspot(pelataran, gerbangMonas, new Vector3(-0.7f, 0, -0.7f), "Gerbang");
        SetHotspot(pelataran, museum, new Vector3(0, -0.3f, 1), "Museum");
        SetHotspot(pelataran, puncak, new Vector3(0, 1, 0), "Puncak");

        // Museum <-> Pelataran
        SetHotspot(museum, pelataran, new Vector3(0, 0.3f, -1), "Pelataran");

        // Puncak <-> Pelataran
        SetHotspot(puncak, pelataran, new Vector3(0, -1, 0), "Pelataran");

        foreach (var loc in all)
            EditorUtility.SetDirty(loc);
        AssetDatabase.SaveAssets();
    }

    static void SetHotspot(LocationData src, LocationData target, Vector3 dir, string label)
    {
        var list = new System.Collections.Generic.List<LocationData.HotspotLink>();
        if (src.hotspots != null) list.AddRange(src.hotspots);
        list.Add(new LocationData.HotspotLink
        {
            targetLocation = target,
            direction = dir.normalized,
            label = label,
            gizmoColor = Color.yellow
        });
        src.hotspots = list.ToArray();
    }

    // ========== SCENE SETUP ==========

    static void SetField(object obj, string name, object val)
    {
        var f = obj.GetType().GetField(name, flags);
        if (f != null) f.SetValue(obj, val);
    }

    static void SetupScene(Material skyMat, GameObject hotspotPrefab, LocationData[] allLocations)
    {
        // --- Root ---
        GameObject root = new GameObject("_VirtualTour");
        root.transform.position = Vector3.zero;

        // --- SkySphere ---
        GameObject skySphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        skySphere.name = "SkySphere";
        skySphere.transform.SetParent(root.transform);
        skySphere.transform.localPosition = Vector3.zero;
        skySphere.transform.localScale = new Vector3(-500f, 500f, 500f);
        Object.DestroyImmediate(skySphere.GetComponent<Collider>());

        MeshRenderer mr = skySphere.GetComponent<MeshRenderer>();
        mr.sharedMaterial = skyMat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
        mr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        mr.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;

        SkyboxController skyCtrl = skySphere.AddComponent<SkyboxController>();
        SetField(skyCtrl, "sphereRenderer", mr);
        SetField(skyCtrl, "skyboxMaterial", skyMat);
        skyCtrl.SetPanorama(AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/360Images/Gerbang utama.jpeg"));

        // --- Camera ---
        GameObject camObj = new GameObject("MainCamera");
        camObj.transform.SetParent(root.transform);
        camObj.transform.localPosition = Vector3.zero;
        camObj.transform.localRotation = Quaternion.identity;
        camObj.tag = "MainCamera";

        Camera cam = camObj.AddComponent<Camera>();
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 2000f;
        cam.fieldOfView = 70f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;

        camObj.AddComponent<AudioListener>();
        // Add URP additional camera data for proper rendering
        System.Type urpCamType = System.Type.GetType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData, Unity.RenderPipelines.Universal.Runtime");
        if (urpCamType != null) camObj.AddComponent(urpCamType);

        MouseLook mouseLook = camObj.AddComponent<MouseLook>();
        AutoRotate autoRotate = camObj.AddComponent<AutoRotate>();
        HotspotManager hotspotManager = camObj.AddComponent<HotspotManager>();

        // --- EventSystem (required for UI clicks) ---
        GameObject esObj = new GameObject("EventSystem", typeof(EventSystem));
        esObj.transform.SetParent(root.transform);
        System.Type uiInputModule = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (uiInputModule != null)
            esObj.AddComponent(uiInputModule);
        else
            esObj.AddComponent<StandaloneInputModule>();

        // --- Canvas ---
        GameObject canvasObj = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObj.transform.SetParent(root.transform);
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // --- Fade Image (full screen black) ---
        GameObject fadeObj = new GameObject("FadeImage", typeof(RectTransform));
        fadeObj.transform.SetParent(canvasObj.transform);
        Image fadeImg = fadeObj.AddComponent<Image>();
        fadeImg.color = Color.black;
        fadeImg.raycastTarget = false;
        SetFullScreenRect(fadeObj.GetComponent<RectTransform>());

        // --- Info Panel (bottom-left) ---
        GameObject infoPanel = new GameObject("InfoPanel", typeof(RectTransform));
        infoPanel.transform.SetParent(canvasObj.transform);
        Image infoBg = infoPanel.AddComponent<Image>();
        infoBg.color = new Color(0, 0, 0, 0.6f);
        infoBg.raycastTarget = false;
        RectTransform infoRt = infoPanel.GetComponent<RectTransform>();
        infoRt.anchorMin = new Vector2(0, 0);
        infoRt.anchorMax = new Vector2(0, 0);
        infoRt.pivot = new Vector2(0, 0);
        infoRt.sizeDelta = new Vector2(550, 220);
        infoRt.anchoredPosition = new Vector2(20, 20);

        GameObject nameTextObj = new GameObject("LocationName", typeof(RectTransform));
        nameTextObj.transform.SetParent(infoPanel.transform);
        Text nameText = nameTextObj.AddComponent<Text>();
        nameText.text = "Monas";
        nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        nameText.fontSize = 28;
        nameText.fontStyle = FontStyle.Bold;
        nameText.color = Color.white;
        nameText.alignment = TextAnchor.LowerLeft;
        SetStretchRect(nameTextObj.GetComponent<RectTransform>(), new Vector2(0, 0.4f), new Vector2(1, 1));

        GameObject descTextObj = new GameObject("Description", typeof(RectTransform));
        descTextObj.transform.SetParent(infoPanel.transform);
        Text descText = descTextObj.AddComponent<Text>();
        descText.text = "Deskripsi lokasi";
        descText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        descText.fontSize = 16;
        descText.color = new Color(0.8f, 0.8f, 0.8f);
        descText.alignment = TextAnchor.UpperLeft;
        descText.horizontalOverflow = HorizontalWrapMode.Wrap;
        SetStretchRect(descTextObj.GetComponent<RectTransform>(), Vector2.zero, new Vector2(1, 0.4f));

        // --- Bottom Navigation ---
        GameObject bottomNav = new GameObject("BottomNav", typeof(RectTransform));
        bottomNav.transform.SetParent(canvasObj.transform);
        Image bottomBg = bottomNav.AddComponent<Image>();
        bottomBg.color = new Color(0, 0, 0, 0.5f);
        bottomBg.raycastTarget = false;
        RectTransform bnRt = bottomNav.GetComponent<RectTransform>();
        bnRt.anchorMin = new Vector2(0.5f, 0);
        bnRt.anchorMax = new Vector2(0.5f, 0);
        bnRt.pivot = new Vector2(0.5f, 0.5f);
        bnRt.sizeDelta = new Vector2(600, 80);
        bnRt.anchoredPosition = new Vector2(0, 40);

        Button prevBtn = CreateButton(bottomNav.transform, "PrevButton", "< Prev", new Vector2(-170f, 0f), new Vector2(160f, 60f));
        Text counterText = CreateText(bottomNav.transform, "Counter", "1 / 9", new Vector2(0f, 0f), new Vector2(80f, 60f), 22, TextAnchor.MiddleCenter);
        Button nextBtn = CreateButton(bottomNav.transform, "NextButton", "Next >", new Vector2(170f, 0f), new Vector2(160f, 60f));

        // --- Nav Toggle Button (top right) ---
        Button toggleBtn = CreateButton(canvasObj.transform, "ToggleNav", "\u2630", new Vector2(-80f, -40f), new Vector2(60f, 60f), 26, TextAnchor.MiddleCenter);

        // --- Nav Panel (right side, hidden by default) ---
        GameObject navPanelRoot = new GameObject("NavPanel", typeof(RectTransform));
        navPanelRoot.transform.SetParent(canvasObj.transform);
        RectTransform npRt = navPanelRoot.GetComponent<RectTransform>();
        npRt.anchorMin = new Vector2(1, 0);
        npRt.anchorMax = new Vector2(1, 1);
        npRt.pivot = new Vector2(1, 0.5f);
        npRt.sizeDelta = new Vector2(300, 0);
        npRt.anchoredPosition = Vector2.zero;

        Image npBg = navPanelRoot.AddComponent<Image>();
        npBg.color = new Color(0, 0, 0, 0.85f);

        GameObject scrollView = new GameObject("ScrollView", typeof(RectTransform));
        scrollView.transform.SetParent(navPanelRoot.transform);
        SetStretchRect(scrollView.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        ScrollRect scrollRect = scrollView.AddComponent<ScrollRect>();
        scrollView.AddComponent<Image>().color = Color.clear;
        scrollView.AddComponent<Mask>().showMaskGraphic = false;

        GameObject content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(scrollView.transform);
        RectTransform cRt = content.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0, 1);
        cRt.anchorMax = new Vector2(1, 1);
        cRt.pivot = new Vector2(0.5f, 1);
        cRt.sizeDelta = new Vector2(0, 0);
        cRt.anchoredPosition = Vector2.zero;

        scrollRect.content = cRt;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 4;
        vlg.padding = new RectOffset(10, 10, 10, 10);
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // --- Component wiring ---
        TransitionManager transMgr = canvasObj.AddComponent<TransitionManager>();
        SetField(transMgr, "fadeImage", fadeImg);

        UIManager uiMgr = canvasObj.AddComponent<UIManager>();
        SetField(uiMgr, "locationNameText", nameText);
        SetField(uiMgr, "descriptionText", descText);
        SetField(uiMgr, "infoPanel", infoPanel);
        SetField(uiMgr, "prevButton", prevBtn);
        SetField(uiMgr, "nextButton", nextBtn);
        SetField(uiMgr, "locationCounter", counterText);

        NavigationPanel navPanelComp = canvasObj.AddComponent<NavigationPanel>();
        SetField(navPanelComp, "panelRoot", navPanelRoot);
        SetField(navPanelComp, "buttonContainer", content.transform);
        SetField(navPanelComp, "toggleButton", toggleBtn);
        GameObject locBtnPrefab = CreateLocationButtonPrefab();
        SetField(navPanelComp, "buttonPrefab", locBtnPrefab);

        SceneController sceneCtrl = root.AddComponent<SceneController>();
        AutoAdvance autoAdvance = root.AddComponent<AutoAdvance>();
        SetField(sceneCtrl, "cameraTransform", camObj.transform);
        SetField(sceneCtrl, "skyboxController", skyCtrl);
        SetField(sceneCtrl, "hotspotManager", hotspotManager);
        SetField(sceneCtrl, "transitionManager", transMgr);
        SetField(sceneCtrl, "uiManager", uiMgr);
        SetField(sceneCtrl, "autoRotate", autoRotate);
        SetField(sceneCtrl, "autoAdvance", autoAdvance);
        SetField(sceneCtrl, "allLocations", allLocations);
        SetField(sceneCtrl, "startingLocationIndex", 0);
        SetField(sceneCtrl, "hotspotPrefab", hotspotPrefab);
        SetField(sceneCtrl, "sphereRadius", 500f);

        SetField(mouseLook, "autoAdvance", autoAdvance);

        // --- Lighting ---
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.gray;
        RenderSettings.fog = false;
    }

    // ========== UI HELPERS ==========

    static Button CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, int fontSize = 18, TextAnchor align = TextAnchor.MiddleCenter)
    {
        GameObject btnObj = new GameObject(name, typeof(RectTransform));
        btnObj.transform.SetParent(parent);
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(1, 1, 1, 0.65f);

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(1, 1, 1, 0.65f);
        cb.highlightedColor = new Color(1, 1, 1, 0.8f);
        cb.pressedColor = new Color(1, 1, 1, 0.9f);
        btn.colors = cb;

        Text txt = new GameObject("Label", typeof(RectTransform)).AddComponent<Text>();
        txt.transform.SetParent(btnObj.transform);
        txt.text = label;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.color = Color.white;
        txt.alignment = align;
        SetStretchRect(txt.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        return btn;
    }

    static Text CreateText(Transform parent, string name, string label, Vector2 pos, Vector2 size, int fontSize, TextAnchor align)
    {
        GameObject txtObj = new GameObject(name, typeof(RectTransform));
        txtObj.transform.SetParent(parent);
        RectTransform rt = txtObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;

        Text txt = txtObj.AddComponent<Text>();
        txt.text = label;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.color = Color.white;
        txt.alignment = align;

        return txt;
    }

    static void SetFullScreenRect(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
    }

    static void SetStretchRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
    }
}
