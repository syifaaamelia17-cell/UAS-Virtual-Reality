# monas animasi — Agent Guide

Unity **6000.4.7f1** URP project for a 360° virtual tour of Monumen Nasional (Monas), Jakarta.

## Project structure

```
Assets/
├── MonasTour/              ← main project folder
│   ├── Buildings/          ← landmark building models (if any)
│   ├── Environment/
│   │   ├── Meshes/
│   │   ├── Materials/
│   │   ├── Textures/
│   │   └── Prefabs/
│   ├── Trees/              ← tree prefab folder
│   ├── Props/PrettyPark/   ← CC0 park assets (fountain, benches, lamps, trees)
│   ├── Scripts/
│   │   ├── MonasBuilder.cs         ← generates Monas monument from primitives
│   │   ├── EnvironmentBuilder.cs   ← builds ground, pathways, trees
│   │   ├── TourController.cs       ← camera navigation between 4 tour spots
│   │   ├── Hotspot.cs              ← click/gaze interaction + info popup
│   │   ├── FlameParticleController.cs ← particle system for lidah api
│   │   ├── DayNightCycle.cs        ← sun rotation + lighting gradient
│   │   ├── SceneSetup.cs           ← coordinates scene building
│   │   └── Editor/
│   │       ├── AutoBuilder.cs      ← auto-builds scene on first project open
│   │       ├── MonasTourSetup.cs   ← Editor window (Monas Tour > Setup Scene)
│   │       └── SceneBuilder.cs     ← full scene builder (Monas Tour > Build Complete Scene)
│   ├── Particles/
│   ├── UI/
│   ├── Audio/
│   └── Scenes/             ← tour scene location
├── Scenes/SampleScene.unity
├── Settings/               ← URP pipeline assets (PC/Mobile)
└── InputSystem_Actions.inputactions
```

## How to run

1. Open project in **Unity Hub** (6000.4.7f1) — no CLI build
2. Scene auto-builds on first open (wait for compile + scene load)
3. Hit **Play** to test
4. Click anywhere in Game view to **lock cursor** → move mouse to look around; press **Escape** to unlock cursor
5. Use `<` / `>` buttons or Prev/Next to navigate spots
6. Walk close to Monas to see info popup (proximity trigger)

## Tour spots (hardcoded in TourController)

| Spot | Position | Description |
|---|---|---|
| Pintu Masuk | (-80, 12, -120) | Entrance view |
| Pelataran Monas | (-40, 3, -30) | Courtyard around Monas |
| Bawah Monas | (-15, 3, -30) | Base of Monas, looking up |
| Puncak Monas | (0, 118, 5) | 115m observation deck |

## Key conventions

- Tour scripts don't use a custom namespace (just UnityEngine + UnityEngine.UI)
- Materials are auto-created in `Assets/MonasTour/Environment/Materials/`
- Pretty Park assets (CC0) are at `Assets/MonasTour/Props/PrettyPark/`
- Free Trees and Japanese Garden Pack from Unity Asset Store can be added to `Assets/MonasTour/Trees/`
- The `MonasBuilder` generates geometry at runtime using primitives + mesh

## Avoid

- Do not commit `Library/`, `Temp/`, `Logs/`, `ProjectSettings/`, `UserSettings/`
- Do not edit `.sln` or `.csproj` manually — Unity regenerates them
- VR/XR is planned but not configured — add XR Plugin when ready
- The `MonasBuilder` flame mesh is a cone; for production replace with a custom 3D model
