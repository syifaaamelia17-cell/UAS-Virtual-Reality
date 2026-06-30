# AGENTS.md

**Monas** — Unity 6000.4.7f1 desktop 360° Virtual Tour project (Indonesian National Monument). Non-VR, mouse-driven.

## Tech stack

- **Unity** 6000.4.7f1, URP 17.4.0, C# 9.0 / .NET Standard 2.1
- **Input System** 1.19.0 (`InputSystem_Actions.inputactions`)
- **Render pipeline**: URP (dual config `PC_RPAsset` / `Mobile_RPAsset`)
- **Build target**: StandaloneWindows64

## Virtual Tour architecture

All custom scripts in `Assets/Scripts/VirtualTour/` (10 files):

| Script | Role |
|--------|------|
| `SceneController.cs` | Singleton manager, loads locations, spawns hotspots |
| `LocationData.cs` | ScriptableObject — name, description, panorama texture, hotspot links |
| `MouseLook.cs` | Click-drag camera rotation |
| `AutoRotate.cs` | Idle auto-rotate after delay |
| `SkyboxController.cs` | Applies panorama texture to inverted sphere |
| `Hotspot.cs` | Interactive point on sphere surface (hover + click) |
| `HotspotManager.cs` | Raycast from camera to detect hotspot clicks |
| `TransitionManager.cs` | Canvas fade in/out between locations |
| `UIManager.cs` | Location name, description, prev/next buttons |
| `NavigationPanel.cs` | Toggleable panel with all-location list |

**Flow**: SceneController → FadeOut → swap sphere texture + hotspot layout → FadeIn.

**9 locations** loaded from ScriptableObject assets (`Assets/Resources/Locations/`). Hotspots are child spheres at `direction * radius` on the inverted sky sphere.

## Scene hierarchy (`SampleScene.unity`)

```
_VirtualTour
├── SkySphere (scale -500,500,500, MeshRenderer + SkyboxController)
├── MainCamera (pos 0,0,0, Camera + AudioListener + MouseLook + AutoRotate + HotspotManager)
└── Canvas (ScreenSpaceOverlay, sortingOrder 100)
    ├── FadeImage (full screen black, Image)
    ├── InfoPanel (anchor bottom-left)
    │   ├── LocationName (Text)
    │   └── Description (Text)
    ├── BottomNav (anchor bottom-center)
    │   ├── PrevButton
    │   ├── Counter (Text)
    │   └── NextButton
    ├── ToggleNav (top-right, hamburger ☰ button)
    └── NavPanel (anchor right, hidden by default)
        └── ScrollView → Content → [LocationButton × 9]
```

## Generated assets (all created via batch mode)

| Asset | Path |
|-------|------|
| `SkySphereMat.mat` | `Assets/Materials/` (URP Unlit, _Cull=0) |
| `Hotspot.prefab` | `Assets/Prefabs/VirtualTour/` (sphere + collider + Hotspot) |
| `LocationButton.prefab` | `Assets/Prefabs/VirtualTour/` (Button + Label Text + Icon Image) |
| 9× LocationData.asset | `Assets/Resources/Locations/` |
| `SampleScene.unity` | `Assets/Scenes/` (fully wired) |

## Texture import settings

- 9 images at `Assets/Textures/360Images/`
- Texture Type: Default, Wrap Mode: Clamp, Max Size: 8192, sRGB: true, MipMaps: true

## Hotspot connections

| Location | Links to |
|----------|----------|
| Gerbang Utama Monas | Pintu Masuk |
| Pintu Masuk | Gerbang Utama, Pelataran Parkir, Gerbang ke Monas |
| Pelataran Parkir | Pintu Masuk, Halaman Parkir |
| Halaman Parkir | Pelataran Parkir, Area Pedagang |
| Area Pedagang | Halaman Parkir, Gerbang ke Monas |
| Gerbang ke Monas | Pintu Masuk, Area Pedagang, Pelataran Monas |
| Pelataran Monas | Gerbang ke Monas, Museum Bersejarah, Puncak Monas |
| Museum Bersejarah | Pelataran Monas |
| Puncak Monas | Pelataran Monas |

## Editor setup

```powershell
# Full automated setup (re-runnable):
& "C:\Program Files\Unity\Hub\Editor\6000.4.7f1\Editor\Unity.exe" -projectPath "." -batchMode -executeMethod SetupVirtualTour.Setup -quit -logFile "setup_log.txt"

# Manual trigger: in Unity Editor, menu Tools > Setup Virtual Tour
```

Script: `Assets/Editor/SetupVirtualTour.cs`

## 360 images

9 equirectangular panoramas in `Assets/Textures/360Images/`:

| File | Represents |
|------|-----------|
| `Gerbang utama.jpeg` | Gerbang Utama Monas |
| `Pintu masuk.jpeg` | Pintu Masuk |
| `Pelataran parkir.jpeg` | Pelataran Parkir |
| `halaman dekat parkir.jpeg` | Halaman Parkir |
| `pedagang.jpeg` | Area Pedagang |
| `gerbang ke monas.jpeg` | Gerbang ke Monas |
| `pelataran monas.jpeg` | Pelataran Monas |
| `museum_bersejarah.jpg` | Museum Bersejarah |
| `puncak_monas.jpg` | Puncak Monas |

**Import settings** (set via editor script): Texture Type: `Default`, Wrap Mode: `Clamp`, Max Size: `8192`.

## Commands

```powershell
# Open project in Unity Hub
& "C:\Program Files\Unity\Hub\Editor\6000.4.7f1\Editor\Unity.exe" -projectPath "."

# Full automated setup (re-runnable):
& "C:\Program Files\Unity\Hub\Editor\6000.4.7f1\Editor\Unity.exe" -projectPath "." -batchMode -executeMethod SetupVirtualTour.Setup -quit -logFile "setup_log.txt"

# Generate .csproj/.slnx (via Unity: Assets > Regenerate project files)
# Attach VS Code debugger: use "Attach to Unity" launch config in .vscode/launch.json
```

## Conventions

- **Script asmdef**: All new runtime scripts currently land in `Assembly-CSharp` (no custom asmdefs yet). Add an asmdef when assembly grows.
- **New scenes** must be added to `ProjectSettings/EditorBuildSettings.asset` (YAML) and registered via File > Build Settings.
- **URP**: Create new URP assets in `Assets/Settings/` matching the `PC_` / `Mobile_` naming convention.
- **Input Actions**: Edit via the `.inputactions` asset in the Unity Inspector (auto-generates C# wrapper).
- **Font**: Unity 6000 uses `LegacyRuntime.ttf` instead of `Arial.ttf` — update any `Resources.GetBuiltinResource<Font>("Arial.ttf")` calls.

## Gotchas

- `.csproj` is auto-generated — do not edit manually (use `AssetPostprocessor.OnGeneratedCSProject` if needed).
- Ignore `Library/`, `Temp/`, `Logs/`, `obj/`, `UserSettings/` — excluded in `.vscode/settings.json`.
- Project version is `0.1.0` — update `ProjectSettings/ProjectSettings.asset` `bundleVersion`.
- Batch mode: close Unity Editor before running `-batchMode` to avoid conflicts.
