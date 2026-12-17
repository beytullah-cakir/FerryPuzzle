using System.Collections;
using System.Collections.Generic;
using FerryPuzzle.Levels;
using UnityEngine;
using UnityEngine.Events;

// Logical deck grid. Cell centers come from "Slot_r_c" empties authored in Ferry.blend,
// so passengers always line up with the modelled tiles.
// Logical r = 0 is the screen top, r = Rows - 1 the screen bottom; c = 0 is the side facing Iskele_Sol.
public class FerryGrid : MonoBehaviour
{
    public int Rows { get; private set; }
    public int Cols { get; private set; }

    // Fired once when the last passenger leaves the deck.
    public UnityEvent OnCleared;

    Transform[,] slots;
    GameObject[,] occupants;
    Direction[] cells; // mirror of occupants' directions, index r * Cols + c, for LevelSolver
    int occupiedCount;
    public float delayTime;

    void Awake()
    {
        var found = new List<(int r, int c, Transform t)>();
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            var p = t.name.Split('_');
            if (p.Length == 3 && p[0] == "Slot" && int.TryParse(p[1], out int r) && int.TryParse(p[2], out int c))
            {
                found.Add((r, c, t));
                Rows = Mathf.Max(Rows, r + 1);
                Cols = Mathf.Max(Cols, c + 1);
            }
        }

        slots = new Transform[Rows, Cols];
        occupants = new GameObject[Rows, Cols];
        cells = new Direction[Rows * Cols];
        // Blender's Slot_0_* row sits at the screen bottom in the game camera, so flip rows:
        // logical row 0 is the screen top and Direction.Down heads to the screen bottom.
        foreach (var (r, c, t) in found) slots[Rows - 1 - r, c] = t;

//        Debug.Assert(found.Count > 0, "FerryGrid: no Slot_r_c children found. Reimport Ferry.blend.", this);
        Debug.Assert(found.Count == Rows * Cols, $"FerryGrid: {found.Count} slots for a {Rows}x{Cols} grid.", this);
    }

    public bool InBounds(int r, int c) => r >= 0 && r < Rows && c >= 0 && c < Cols;

    public bool IsFree(int r, int c) => InBounds(r, c) && occupants[r, c] == null;

    public GameObject Get(int r, int c) => InBounds(r, c) ? occupants[r, c] : null;

    public Vector3 CellCenter(int r, int c) => slots[r, c].position;

    // World vector from slot (0,0) to slot (dr,dc); CellStep(1,0) points to screen bottom, CellStep(0,1) to the right.
    public Vector3 CellStep(int dr, int dc) => slots[dr, dc].position - slots[0, 0].position;

    public bool IsPathClear(int r, int c) => InBounds(r, c) && LevelSolver.IsPathClear(cells, Rows, Cols, r, c);

    // The nearest piece standing in (r, c)'s exit path, or null.
    public GameObject FirstBlocker(int r, int c)
    {
        if (!InBounds(r, c)) return null;
        int i = LevelSolver.FirstBlocker(cells, Rows, Cols, r, c);
        return i < 0 ? null : occupants[i / Cols, i % Cols];
    }

    // Boosters are off for now.
    // // Wrench: only allowed when the turned piece leaves the level solvable.
    // public bool CanFlip(int r, int c) => InBounds(r, c) && LevelSolver.CanFlip(cells, Rows, Cols, r, c);
    //
    // public void Flip(int r, int c) => cells[r * Cols + c] = LevelSolver.Opposite(cells[r * Cols + c]);
    //
    // // Hint: a piece that can leave right now, or null.
    // public GameObject FindClear()
    // {
    //     int i = LevelSolver.FindClear(cells, Rows, Cols);
    //     return i < 0 ? null : occupants[i / Cols, i % Cols];
    // }
    //
    // // A random pipe still on the grid, or null.
    // public GameObject RandomOccupant()
    // {
    //     var all = new List<GameObject>();
    //     foreach (var o in occupants) if (o != null) all.Add(o);
    //     return all.Count == 0 ? null : all[Random.Range(0, all.Count)];
    // }
    //
    // // World point one cell past the grid edge along (r, c)'s exit direction.
    // public Vector3 ExitPoint(int r, int c)
    // {
    //     int dr = 0, dc = 0;
    //     switch (cells[r * Cols + c])
    //     {
    //         case Direction.Down: dr = 1; break;
    //         case Direction.Up: dr = -1; break;
    //         case Direction.Left: dc = -1; break;
    //         case Direction.Right: dc = 1; break;
    //     }
    //     while (InBounds(r + dr, c + dc)) { r += dr; c += dc; }
    //     return CellCenter(r, c) + dr * CellStep(1, 0) + dc * CellStep(0, 1);
    // }

    public bool Place(GameObject passenger, int r, int c, Direction dir)
    {
        if (!IsFree(r, c) || dir == Direction.None) return false;
        occupants[r, c] = passenger;
        cells[r * Cols + c] = dir;
        occupiedCount++;
        // Position only: slot axes follow Blender's Z-up, so the passenger keeps its own rotation.
        passenger.transform.position = slots[r, c].position;
        passenger.transform.SetParent(slots[r, c], true);
        return true;
    }

    public GameObject Remove(int r, int c)
    {
        var p = Get(r, c);
        if (p == null) return null;
        occupants[r, c] = null;
        cells[r * Cols + c] = Direction.None;
        if (--occupiedCount == 0)
        {
            StartCoroutine(DelayedAction(delayTime));
        }
        return p;
    }

    private IEnumerator DelayedAction(float delay)
    {
        yield return new WaitForSeconds(delay);
        OnCleared?.Invoke();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        foreach (var t in GetComponentsInChildren<Transform>())
            if (t.name.StartsWith("Slot_")) Gizmos.DrawWireCube(t.position, Vector3.one * 0.3f);
    }
}
