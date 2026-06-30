# Setup Guide — Monas Tour

## Step 1: Open in Unity
1. Buka Unity Hub
2. Add project dari folder ini
3. Buka dengan Unity 6000.4.7f1
4. Tunggu import selesai (Unity akan process Pretty Park assets + scripts)

## Step 2: Build the Scene
1. Di menu bar: **Monas Tour > Build Complete Scene**
2. Semua akan ter-generate: Monas, ground, pathway, fountains, benches, UI, lighting

## Step 3: (Optional) Download Free Trees
1. Buka Window > Asset Store
2. Search "Free Trees" — install (4 trees: palm, oak, poplar, fir)
3. Drag prefabs ke `Assets/MonasTour/Trees/`
4. Assign ke `EnvironmentBuilder.treePrefabs` di scene

## Step 4: Play & Test
1. Hit Play
2. Drag mouse untuk look around
3. Klik < dan > buttons untuk navigasi antar spot
4. Arahkan pandangan ke Monas lalu klik untuk info popup

## Scripts Overview

| Script | Function |
|---|---|
| `MonasBuilder.cs` | Generate Monas dari primitives (base, obelisk, deck, flame) |
| `EnvironmentBuilder.cs` | Generate ground, pathways, trees |
| `TourController.cs` | Navigasi 4 spot + camera look |
| `Hotspot.cs` | Klik interaction + info popup |
| `FlameParticleController.cs` | Particle system buat api |
| `DayNightCycle.cs` | Rotasi matahari + warna lighting |
| `SceneBuilder.cs` | Editor script (Monas Tour > Build Complete Scene) |

## File Locations
- Pretty Park assets: `Assets/MonasTour/Props/PrettyPark/Assets/`
- Materials (auto-generated): `Assets/MonasTour/Environment/Materials/`
- Scene: `Assets/Scenes/SampleScene.unity` (atau bikin baru)
