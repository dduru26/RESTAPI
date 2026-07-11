# Unity REST API Assignment — Player Data Viewer

## Objective

Deserialize remote JSON data into C# classes and display it using a structured, intuitive Unity UI. The project demonstrates working with APIs, designing modular C# code, and applying clean UI principles to present external structured data in a Unity-based application.

## What it does

The app fetches a player's data from a public [jsonbin.io](https://jsonbin.io) bin and renders it in-scene:

- **Header panel** — player name, level, and a health slider/value
- **Position panel** — X / Y / Z world position
- **Inventory panel** — a scrollable list of items, each showing name, quantity, and weight (with computed total weight per stack)
- **Controls** — Refresh button, sort dropdown (Name / Quantity / Weight), and a live search field for filtering inventory
- **Status/error state** — a status label reports loading and failure states (e.g. bad URL, unreachable server, malformed JSON) instead of the UI silently doing nothing

## Project structure

```
Assets/
├── Scenes/
│   └── SampleScene.unity          # Main scene with the UI hierarchy
├── Prefabs/
│   └── InventoryItemView.prefab   # One row in the inventory list
└── Scripts/
    ├── JSonModels.cs              # Serializable data models matching the API JSON shape
    ├── Jsonbinplayerdataservice.cs# Fetches + deserializes data from the API
    ├── Playerdataview.cs          # Binds fetched data to the UI, handles sort/search/refresh
    └── Inventoryitemview.cs       # View logic for a single inventory row
```

## Architecture

**Data models (`JSonModels.cs`)**
Plain `[Serializable]` classes mirror the JSON returned by the bin:
- `BinResponse` → `record` (`PlayerData`) + `metadata` (`BinMetadata`)
- `PlayerData` → `playerName`, `level`, `health`, `position` (`Vector3Data`), `inventory` (`List<InventoryItem>`)
- `Vector3Data.ToVector3()` converts the JSON-friendly `x/y/z` floats into a `UnityEngine.Vector3`
- `InventoryItem.TotalWeight` is a computed property (`weight * quantity`)

**Service layer (`JsonBinPlayerDataService`)**
A `MonoBehaviour` implementing an `IPlayerDataService` contract:
- `FetchData()` starts a coroutine that calls the API via `UnityWebRequest`, with a configurable timeout
- Guards against overlapping requests while one is already in flight
- Uses `JsonUtility.FromJson<BinResponse>` to deserialize the response
- Surfaces two events — `OnDataLoaded` and `OnLoadFailed` — so the UI layer never needs to know how the data was fetched
- Exposes a `simulateFailure` inspector toggle for demoing error handling without touching the network

**View layer (`PlayerDataView` + `InventoryItemView`)**
- `PlayerDataView` subscribes to the service's events, populates the header/position/inventory panels, and owns UI-only state (current sort mode, current search text)
- Sorting and filtering are done in-memory with LINQ over the already-fetched data, so switching sort/search doesn't re-hit the network
- Inventory rows are instantiated from a prefab and bound via `InventoryItemView.Bind(InventoryItem)`, keeping row-rendering logic out of the parent view
- Decoupling the view from the service through an interface (`IPlayerDataService`) means the UI could be pointed at a mock/local data source for testing without modification

## Requirements

- Unity **6000.4.5f1** (Unity 6)
- Input System, UGUI, and TextMeshPro packages (already declared in `Packages/manifest.json`)
- Internet access at runtime to reach the jsonbin.io endpoint

## Running it

1. Open the project in Unity 6000.4.5f1.
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press Play. The view fetches data automatically on start; use the **Refresh** button to re-fetch, the **dropdown** to change sort order, and the **search field** to filter inventory by name.
4. To see error handling, enable `Simulate Failure` on the `JsonBinPlayerDataService` component before pressing Play.
