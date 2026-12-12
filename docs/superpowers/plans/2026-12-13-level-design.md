# Solvable Level Generator Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Generate, hand-edit and validate guaranteed-solvable 8×4 ferry levels in the Editor, and load them at runtime with grid-based path checks.

**Architecture:** A pure C# `LevelSolver` (own asmdef, EditMode-tested) owns the rules: path check, greedy solve, reverse-placement generation. `LevelData` (ScriptableObject) stores cells; a custom inspector edits/generates/validates it. At runtime `LevelLoader` spawns passengers into `FerryGrid`, and `Passenger` asks `FerryGrid` (which uses `LevelSolver`) whether its path is clear instead of raycasting.

**Tech Stack:** Unity 6, C#, Unity Test Framework 1.8.0 (NUnit, EditMode), Cinemachine (existing shake), Input System (existing tap).

**Spec:** `docs/superpowers/specs/2026-12-13-level-design-design.md`

## Global Constraints

- All code, names and comments in English.
- Grid is 8 rows × 4 cols. `r = 0` is the screen-top end (closed), `r = 7` the screen-bottom end; `c = 0` left, `c = 3` right.
- Directions only `Down, Left, Right` (plus `None` for empty). Path rules:
  - Down: cells `r+1 … rows-1` in column `c` empty.
  - Left: cells `c-1 … 0` in row `r` empty.
  - Right: cells `c+1 … cols-1` in row `r` empty.
- Cell index is `r * cols + c` everywhere.
- Lives, win screen, level sequence/progress and runtime generation are out of scope.

## Review Focus

- Generator asked for more passengers than can fit (e.g. 32 on 8×4): must terminate and return a solvable result flagged `MetTarget = false`, never hang. Test in Task 2.
- Level asset whose size differs from the ferry's slot grid: loader logs an error and spawns nothing. Check in Task 5.
- Hand-edited locked level loaded at runtime: loader logs an error naming the stuck cells. Check in Task 5.
- Tapping a passenger that is already walking: ignored; it must not shake the camera or touch the grid again. Check in Task 5.
- Removing the last passenger fires `FerryGrid.OnCleared` exactly once. Check in Task 4.

---

### Task 1: LevelSolver rules (path check + solve)

**Files:**
- Create: `Assets/Scripts/Levels/FerryPuzzle.Levels.asmdef` (name `FerryPuzzle.Levels`, no references, `autoReferenced: true`)
- Create: `Assets/Scripts/Levels/Direction.cs`
- Create: `Assets/Scripts/Levels/LevelSolver.cs`
- Create: `Assets/Tests/EditMode/FerryPuzzle.Levels.Tests.asmdef` (references `FerryPuzzle.Levels`, `UnityEngine.TestRunner`, `UnityEditor.TestRunner`; `includePlatforms: ["Editor"]`; `overrideReferences: true`, `precompiledReferences: ["nunit.framework.dll"]`; `defineConstraints: ["UNITY_INCLUDE_TESTS"]`)
- Test: `Assets/Tests/EditMode/LevelSolverTests.cs`

**Interfaces:**
- Produces:
  - `public enum Direction { None, Down, Left, Right }` (namespace `FerryPuzzle.Levels`)
  - `public readonly struct SolveResult { public bool Solvable; public int Depth; public List<int> StuckCells; }` (stuck = cell indices left over)
  - `public static class LevelSolver`
    - `public static bool IsPathClear(Direction[] cells, int rows, int cols, int r, int c)`
    - `public static SolveResult Solve(Direction[] cells, int rows, int cols)` (does not mutate input)

- [ ] **Step 1: Write the failing tests** in `LevelSolverTests.cs`:
  - `EmptyGrid_IsSolvable_DepthZero`: 8×4 all `None` → `Solvable == true`, `Depth == 0`.
  - `Down_BlockedByCellBelow`: `(2,1)=Down`, `(5,1)=Left` → `IsPathClear(..,2,1) == false`; `(5,1)` Left is clear.
  - `Right_ClearToEdge`: only `(0,0)=Right` → clear.
  - `FacingPair_IsLocked`: `(3,1)=Right`, `(3,2)=Left` → `Solvable == false`, `StuckCells` contains `3*4+1` and `3*4+2`.
  - `Chain_DepthCountsRounds`: `(0,0)=Down`, `(4,0)=Right`, `(4,1)=Down` → Solvable, `Depth == 3` (round 1 removes (4,1), round 2 (4,0), round 3 (0,0)).
  - `Solve_DoesNotMutateInput`: copy before/after equal.

- [ ] **Step 2: Run tests, expect compile failure / FAIL**
  Run: Unity Test Runner (Window > General > Test Runner > EditMode > Run All), or with the Editor closed:
  `"<Unity.exe>" -batchmode -projectPath C:/.PROJECTS/FerryPuzzle -runTests -testPlatform EditMode -testResults C:/.PROJECTS/FerryPuzzle/Temp/editmode.xml`
  Expected: `LevelSolver` not found.

- [ ] **Step 3: Implement `Direction`, `SolveResult`, `IsPathClear`, `Solve`.**
  `Solve`: copy cells; loop: collect every non-empty cell whose path is clear in the copy *at the start of the round*, clear them all, `Depth++`; stop when a round removes nothing. Solvable iff no non-empty cell remains.

- [ ] **Step 4: Run tests.** Expected: 6 PASS.

- [ ] **Step 5: Commit**
  `git add Assets/Scripts/Levels Assets/Tests && git commit -m "Add LevelSolver path check and greedy solve"`

---

### Task 2: Reverse-placement generator

**Files:**
- Modify: `Assets/Scripts/Levels/LevelSolver.cs`
- Test: `Assets/Tests/EditMode/LevelSolverTests.cs`

**Interfaces:**
- Consumes: Task 1.
- Produces:
  - `public struct GenerateResult { public Direction[] Cells; public int Placed; public int Depth; public int Seed; public bool MetTarget; }`
  - `public static GenerateResult Generate(int rows, int cols, int passengerCount, int minDepth, int maxDepth, int seed, int maxAttempts = 200)`

- [ ] **Step 1: Write the failing tests:**
  - `Generate_HundredSeeds_AllSolvableWithCount`: for seed 0..99, `Generate(8,4,16,1,99,seed)` → `Placed == 16`, `Solve(...).Solvable`, `Depth == Solve(...).Depth`.
  - `Generate_SameSeed_SameResult`: two calls with seed 42 → equal `Cells`.
  - `Generate_CellsSizedToGrid`: `Cells.Length == 32`.
  - `Generate_ImpossibleCount_TerminatesFlagged`: `Generate(8,4,32,1,99,7,maxAttempts:20)` returns; `Solve(result.Cells).Solvable == true`; if `Placed < 32` then `MetTarget == false`.
  - `Generate_DepthTarget_RespectedWhenMet`: `Generate(8,4,12,3,5,1)`; if `MetTarget` then `3 <= Depth <= 5`.

- [ ] **Step 2: Run tests.** Expected: FAIL (`Generate` missing).

- [ ] **Step 3: Implement `Generate`.**
  Per attempt `a` use `new System.Random(seed + a)`:
  ```
  cells = all None
  repeat passengerCount times:
      candidates = every (empty cell, dir in {Down, Left, Right}) where IsPathClear holds if that cell had dir
      if none: break
      place a random candidate
  depth = Solve(cells).Depth
  ok = placed == passengerCount && minDepth <= depth <= maxDepth
  if ok: return with MetTarget = true, Seed = seed + a
  keep the attempt with the most placed, then depth closest to [minDepth, maxDepth]
  ```
  After all attempts return the kept one with `MetTarget = false`. Every returned result is solvable by construction (play order = reverse of placement); still self-check: throw `InvalidOperationException` if `Solve(cells).Solvable` is false.

- [ ] **Step 4: Run tests.** Expected: all PASS.

- [ ] **Step 5: Commit**
  `git commit -am "Add reverse-placement level generator"` (plus `git add` for any new file)

---

### Task 3: LevelData asset + inspector

**Files:**
- Create: `Assets/Scripts/Levels/LevelData.cs`
- Create: `Assets/Scripts/Levels/Editor/FerryPuzzle.Levels.Editor.asmdef` (references `FerryPuzzle.Levels`; `includePlatforms: ["Editor"]`)
- Create: `Assets/Scripts/Levels/Editor/LevelDataEditor.cs`
- Create: `Assets/Levels/` (folder for assets)

**Interfaces:**
- Consumes: Tasks 1–2.
- Produces:
  - `[CreateAssetMenu(menuName = "FerryPuzzle/Level")] public class LevelData : ScriptableObject { public int rows = 8; public int cols = 4; public Direction[] cells; public Direction Get(int r, int c); }`
  - `OnValidate` resizes `cells` to `rows * cols` keeping existing entries.

- [ ] **Step 1: Implement `LevelData`.**

- [ ] **Step 2: Implement `LevelDataEditor : Editor` for `LevelData`:**
  - Grid of `rows × cols` buttons, row 0 on top. Labels: `""`, `"↓"`, `"←"`, `"→"`. Click cycles `None → Down → Left → Right → None`.
  - Generate panel fields: passenger count (default 16), min depth (1), max depth (99), seed (0 = random via `Environment.TickCount`). Button calls `LevelSolver.Generate` and writes `Cells`. Show `HelpBox` warning when `MetTarget == false` ("Placed X/Y, depth D").
  - Always-visible validation from `LevelSolver.Solve`: `HelpBox` Info "Solvable, depth N, P passengers" or Error "LOCKED"; stuck cells' buttons tinted red (`GUI.backgroundColor`).
  - All edits via `Undo.RecordObject(target, ...)` then `EditorUtility.SetDirty(target)`.

- [ ] **Step 3: Verify in Editor.**
  Create `Assets/Levels/Level_001.asset` via Create > FerryPuzzle > Level. Expected: 8×4 empty grid, "Solvable, depth 0, 0 passengers". Set (3,1)=→ and (3,2)=←: Error "LOCKED", both red. Ctrl+Z restores. Generate with 16: 16 arrows, Info box solvable. Console: no errors.

- [ ] **Step 4: Commit**
  `git add Assets/Scripts/Levels Assets/Levels && git commit -m "Add LevelData asset and generator inspector"`

---

### Task 4: FerryGrid owns directions and the cleared event

**Files:**
- Modify: `Assets/Scripts/FerryGrid.cs`

**Interfaces:**
- Consumes: `Direction`, `LevelSolver.IsPathClear`.
- Produces (replacing current `Place`/`Remove`):
  - `public UnityEvent OnCleared;`
  - `public bool Place(GameObject passenger, int r, int c, Direction dir)` (stores dir in a `Direction[] cells` mirror, index `r * Cols + c`)
  - `public bool IsPathClear(int r, int c)` → `LevelSolver.IsPathClear(cells, Rows, Cols, r, c)`
  - `public GameObject Remove(int r, int c)` clears both arrays; when the last occupant is removed, invoke `OnCleared` once.
  - `public Vector3 CellStep(int dr, int dc)`: world vector between neighbouring slots (`slots[dr,dc].position - slots[0,0].position`), for facing.
  - Keep `Rows`, `Cols`, `InBounds`, `IsFree`, `Get`, `CellCenter`.

- [ ] **Step 1: Implement the changes.** Track an occupied count; `OnCleared` fires when it goes 1 → 0, never on an empty `Remove`.

- [ ] **Step 2: Verify compile** (Console: no errors). `OnCleared` firing is checked in Task 5 Step 4.

- [ ] **Step 3: Commit**
  `git commit -am "FerryGrid: store directions, path check, OnCleared"`

---

### Task 5: LevelLoader + Passenger uses the grid

**Files:**
- Create: `Assets/Scripts/LevelLoader.cs`
- Modify: `Assets/Scripts/Passenger.cs`
- Scene (by hand in Unity): `Assets/Scenes/SampleScene.unity`

**Interfaces:**
- Consumes: Task 4 `FerryGrid` API, `LevelData`, `LevelSolver.Solve`.
- Produces:
  - `public class LevelLoader : MonoBehaviour { public LevelData level; public Passenger passengerPrefab; public FerryGrid grid; }`
  - `Passenger.Init(FerryGrid grid, int r, int c, Direction dir)`

- [ ] **Step 1: Implement `LevelLoader.Start()`:**
  - If `level.rows != grid.Rows || level.cols != grid.Cols`: `Debug.LogError` with both sizes, return.
  - `Solve(level.cells, ...)`; if not solvable `Debug.LogError` listing stuck cells as `(r,c)`; continue spawning (designer sees the problem in play).
  - For each non-`None` cell: `Instantiate(passengerPrefab)`, `grid.Place(go, r, c, dir)`, face it: `Down = grid.CellStep(1,0)`, `Right = grid.CellStep(0,1)`, `Left = -Right`; `transform.rotation = Quaternion.LookRotation(vec.normalized, Vector3.up)`; then `passenger.Init(grid, r, c, dir)`.

- [ ] **Step 2: Modify `Passenger`:**
  - Add `Init` storing grid, r, c, dir.
  - `ChechForward()`: if `isMove` return (already walking). If `grid.IsPathClear(r, c)`: `grid.Remove(r, c)`, `isMove = true`, `gameObject.layer = layerIndex`. Else `impulse.GenerateImpulse()`. The physics raycast and `hitLayers` are no longer used for this check; keep the `Debug.DrawRay` or remove it with the raycast.
  - Walking, `Right`/`Left` trigger turns and `Destroy` stay unchanged.

- [ ] **Step 3: Scene setup (in Unity):** delete `Passenger` and `Passenger (1)` from the scene; add an empty `LevelLoader` object, assign `Level_001`, `Assets/Prefabs/Passenger.prefab`, and the `Ferry`'s `FerryGrid`. Add a temporary `Debug.Log("Cleared")` listener to `FerryGrid.OnCleared` in the Inspector. Save scene.

- [ ] **Step 4: Play-mode verification:**
  - Passengers appear on the tile centres, arrows match the inspector (↓ faces screen bottom).
  - Tap a blocked passenger: shake, nothing moves. Tap a free one: it walks off; tap it again while walking: nothing happens.
  - A passenger blocked by the one that just left becomes free right away.
  - Clear the deck: Console shows `Cleared` once.
  - Set `Level_001` rows to 7 and play: one size-mismatch error, no passengers. Restore 8.
  - Make a locked level by hand and play: error lists the stuck cells.
  - Watch exits from every edge (left, right, bottom, from several rows/columns): passengers reach a pier. If some lanes miss the `Right`/`Left` triggers, note which; fixing trigger placement is a follow-up, not this task.

- [ ] **Step 5: Commit**
  `git add Assets/Scripts/LevelLoader.cs Assets/Scripts/Passenger.cs Assets/Scenes/SampleScene.unity && git commit -m "Load levels into FerryGrid; grid-based path check"`
