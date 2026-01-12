# The Gathering Storm (WW2 RTS) — Unity 2.5D Scaffold

This repo scaffold gives you a **working RTS “spine”**:
- Grid-backed world (data-only tiles; **no tile GameObjects**)
- A* pathfinding on the grid
- Unit click-select + right-click move
- Optional debug grid gizmos

## Quick start (Unity)
1. Create a new Unity project (3D Core is fine).
2. Copy this scaffold’s `Assets/` folder into your Unity project (or merge).
3. Create layers:
   - `Ground`
   - `Unit`
4. Scene setup:
   - Add a Plane → set Layer = `Ground`
   - Create empty GameObject `GridManager` → add `GridManager.cs`
   - Create empty GameObject `RTSInput` → add `RTSInput.cs`
   - Create a few Capsule objects → set Layer = `Unit` → add `UnitMotor.cs`
   - In `RTSInput`, set:
     - `Ground Mask` = Ground
     - `Unit Mask` = Unit
5. Press Play:
   - Left-click a unit to select
   - Right-click on the ground to move (units avoid “sea” demo area)

## Notes
- The grid uses Unity **XZ** plane (Y is height).
- `GridManager` currently generates a simple demo map (top band = sea/blocked).
- Next upgrades:
  - box drag selection, multi-unit move + formations
  - fog of war per tile (updated by chunks)
  - chunked rendering & macro path routing

Happy building.
