# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a Unity3D-based virtual geography teaching game (毕业设计 project). It builds an explorable 3D Earth using real-world geographic data (GeoJSON vector data, DEM elevation data). The player flies a plane around a spherical Earth, picking up and delivering packages to cities.

**Core tech stack:** Unity 2020.3+ LTS, C# (.NET 4.x), Unity Input System, TextMeshPro, GeoJSON.Net, compute shaders.

**Academic context:** This is a graduation thesis project. All modifications should remain explainable for thesis defense. Data source attribution must be preserved.

---

## Development Commands

This is a standard Unity project. There is no custom CLI build script or automated test suite.

- **Open project:** Launch Unity Hub → Open → select repository root.
- **Play in editor:** Open `Assets/Scenes/` scene files and press Play.
- **Build:** Unity Editor → `File > Build Settings > Build`.
- **Command-line build (if needed):**
  ```bash
  "<UnityEditorPath>/Unity.exe" -quit -batchmode -projectPath "I:/毕业项目/GraduationProject" -executeMethod BuildScript.Build
  ```
- **Pre-build sanity check:** Select the `BuildReadyTest` GameObject in the scene and click its Inspector button. It asserts that debug flags (`player.debug_lockMovement`, `questSystem.cycleThroughStartSettings`, etc.) are reset for release.

---

## High-Level Architecture

### 1. Game State Machine & Input Gating

`GameController` manages a **stack-based state machine** (`GameState`: InMainMenu, Playing, ViewingMap, Paused, GameOver).

- **State transitions:** `SetState()` pushes onto the stack; `ReturnToPreviousState()` pops. Pause pushes `Paused` and sets `Time.timeScale = 0`; unpausing pops back.
- **Input gating:** `PlayerInputHandler` is the sole input router. All gameplay input (movement, camera, package drop) is guarded behind `GameController.IsState(GameState.Playing)`. UI input (pause, map toggle) is allowed in a broader set of states.
- **UIManager** toggles between `Playing` and `ViewingMap`, and delegates pause to `PauseMenu`.

When adding new gameplay features, always gate them behind the appropriate `GameState` check; do not bypass `PlayerInputHandler`.

### 2. Spherical World Coordinate System

All gameplay occurs on a sphere with radius `TerrainHeightSettings.worldRadius`.

- **Central authority:** `GeoMaths` provides the canonical conversions:
  - `CoordinateToPoint(coord, radius)` — lat/lon (radians) → 3D point.
  - `PointToCoordinate(pointOnUnitSphere)` — 3D point → lat/lon.
  - `DistanceBetweenPointsOnUnitSphere(a, b)` — great-circle distance.
- **Player movement:** `Player` orients itself to the sphere surface (gravity points to center). Elevation is an offset from `worldRadius`. Forward movement follows the tangent plane.
- **Terrain & lookups:** `WorldLookup` uses a GPU compute shader to asynchronously query terrain height and country index at any `Coordinate`. It uses `AsyncGPUReadback` when supported; otherwise falls back to synchronous buffer read.

When adding new world-positioned objects, use `GeoMaths.CoordinateToPoint` and normalize vectors against `worldRadius`.

### 3. Terrain Generation Pipeline

Terrain generation is an **editor-time offline process**. Runtime loads pre-baked meshes.

**Pipeline flow (TerrainGenerator):**
1. `StartGenerating()` → reads `CountryData` (GeoJSON polygons).
2. `TerrainHeightProcessor.ProcessHeightMap()` → produces a `RenderTexture` from DEM data.
3. Compute shader `vertexCompute` finds icosphere points inside each polygon.
4. `PolygonProcessor.ProcessPolygon()` reprojects the polygon to reduce distortion for triangulation.
5. `Triangulator.Triangulate()` generates indices.
6. Compute shader `meshNormalsCompute` calculates per-vertex normals from the heightmap.
7. Meshes are combined per country (`MeshCombineMode`: OneMeshPerPolygon / OneMeshPerCountry / MultipleMeshesPerCountry).
8. `Save()` serializes meshes to binary + outline paths to JSON.

**Runtime:** `MeshLoader.Load()` reads the pre-baked binary/TextAsset. The game scene does **not** run the full generator.

When modifying terrain logic, distinguish between editor-generation code (`TerrainGenerator`, `Generator`) and runtime code (`MeshLoader`, `WorldLookup`).

### 4. Quest Lifecycle & Scoring

**Active quest flow (QuestSystem):**
1. `QuestCreator.CreateQuest()` picks weighted random `Location`s, avoiding the last 5 quests.
2. `QuestSystem.SetNewActiveQuest()` spawns a `HotAirBalloon` at the pickup city.
3. Player flies to balloon → `OnPickup()` updates UI and shows localized destination message.
4. Player presses drop (`PlayerInputHandler` → `TryDropPackage()`).
5. `Player.DropPackage()` instantiates a `Package` with physics.
6. `HandleDelivery()` coroutine waits for:
   - `Package` to land and query terrain info asynchronously via `WorldLookup`.
   - Target city terrain height lookup to complete.
7. `DeliveryResult` is calculated (distance, ocean landing, correct country).
8. `CreateResultMessage()` produces localized feedback strings.
9. Score is accumulated; boost time is added to `Player`.

**Timed mode:** Default 15-minute timer. When time expires, `GameOver()` triggers the stats screen. Player can "Continue in Endless Mode" which sets `inEndlessMode = true`.

When editing quest logic, note that `HandleDelivery` is a coroutine with async GPU dependencies. Do not introduce blocking waits.

### 5. Input System Architecture

- **Source of truth:** Unity Input System with a generated `PlayerAction` C# class (from an Input Action asset).
- **RebindManager:** Instantiates `activePlayerActions`, loads saved overrides from `PlayerPrefs`, and persists new bindings. It supports interactive rebinding via `RebindUI`.
- **Routing:** `PlayerInputHandler` reads from `RebindManager.Instance.activePlayerActions` and dispatches to `Player`, `GameCamera`, `QuestSystem`, `UIManager`, and `SolarSystemManager`.

When adding new input actions, regenerate the `PlayerAction` class (or manually extend it), then wire it in `PlayerInputHandler`.

### 6. Localization System

- **Storage:** Per-language JSON files under `Assets/Data/Localization/<Language>/` (e.g., `MenuLocalization.json`, `CountryLocalization.json`).
- **Runtime:** `LocalizationManager` loads language packs. `StringLocalizer` binds UI text elements to keys.
- **Editor tool:** `LocalizationUpdater` provides CRUD operations that apply atomically across **all** language files simultaneously (add, rename, remove entries). This ensures keys stay in sync.
- **Cities:** `CityNameLocalizer` handles city-specific names separately from the general localization system.

When adding new UI text, add the key to **all** language JSONs, or use `LocalizationUpdater` in the editor.

---

## Code Organization Conventions

- **PascalCase** for public members, **camelCase** for private.
- **Scripts/Game/** — runtime gameplay logic.
- **Scripts/Generation/** — editor-time generators and preprocessing.
- **Scripts/Menu/** — UI menus and settings.
- **Scripts/Localization/** — language loading and editor updater.
- **Scripts/Types/** — plain data structs (`Coordinate`, `Country`, `City`, `Shape`).

---

## Data Sources & Attribution

This project uses real-world geographic data. Maintaining attribution is required for academic integrity.

| Data Type | Source | License | File Location |
|-----------|--------|---------|---------------|
| Country boundaries | Natural Earth Data (NGA-supported) | Public Domain | `Assets/Data/Countries/Source/Countries (low res).txt` |
| City locations | GeoNames + Natural Earth | CC BY / Public Domain | `Assets/Data/Countries/Source/City Data.txt` |
| Capitals | mledoze/countries (GitHub) | — | `Assets/Data/Countries/Capitals.json` |
| Lakes | Natural Earth 1:10m | Public Domain | `Assets/Data/Countries/Source/ne_10m_lakes.txt` |
| Coastlines | Natural Earth 1:50m | Public Domain | `Assets/Data/Countries/Source/ne_50m_coastline.txt` |
| City lights | NASA Earth Observatory | Public Domain | `Assets/Data/City Lights/Light map.png` |
| Terrain height/texture | NASA Visible Earth | Public Domain | `Assets/Data/Height/Topo Custom3 16x8.png` |

---

## Key Files for Common Tasks

- **Add/modify cities or quest locations:** `Assets/Scripts/Game/Quest/Locations.cs` (curated location list with weights).
- **Change spherical world size or height multiplier:** `TerrainHeightSettings` ScriptableObject / `Assets/Scripts/Generation/Terrain/Settings/TerrainHeightSettings.cs`.
- **Modify input bindings:** Unity Input Action asset (generates `PlayerAction.cs`).
- **Add a new language:** Create folder under `Assets/Data/Localization/` and add the language to `LocalizationManager`.
- **Modify delivery result messages / scoring:** `QuestSystem.CreateResultMessage()` and `CalculateScore()`.
- **Regenerate terrain meshes:** Run `TerrainGenerator` in the editor scene, then click Save.
