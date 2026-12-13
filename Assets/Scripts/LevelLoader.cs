using FerryPuzzle.Levels;
using UnityEngine;
using UnityEngine.Serialization;

// Spawns the passengers of a LevelData onto the ferry's deck grid.
public class LevelLoader : MonoBehaviour
{
    public LevelData level;
    [FormerlySerializedAs("passengerPrefab")] public Pipeline pipelinePrefab;
    public FerryGrid grid;

    void Start()
    {
        if (!level || !grid || !pipelinePrefab)
        {
            Debug.LogError("LevelLoader: assign level, pipelinePrefab and grid in the Inspector.", this);
            return;
        }
        if (level.cells == null || level.cells.Length != level.rows * level.cols)
        {
            Debug.LogError($"LevelLoader: level '{level.name}' has {level.cells?.Length ?? 0} cells, expected {level.rows * level.cols}.", this);
            return;
        }
        if (level.rows != grid.Rows || level.cols != grid.Cols)
        {
            Debug.LogError($"LevelLoader: level '{level.name}' is {level.rows}x{level.cols} but the ferry grid is {grid.Rows}x{grid.Cols}.", this);
            return;
        }

        var check = LevelSolver.Solve(level.cells, level.rows, level.cols);
        if (!check.Solvable)
        {
            var stuck = string.Join(", ", check.StuckCells.ConvertAll(i => $"({i / level.cols},{i % level.cols})"));
            Debug.LogError($"LevelLoader: level '{level.name}' is LOCKED. Stuck cells: {stuck}", this);
        }

        Vector3 down = grid.CellStep(1, 0).normalized;
        Vector3 right = grid.CellStep(0, 1).normalized;

        for (int r = 0; r < level.rows; r++)
        {
            for (int c = 0; c < level.cols; c++)
            {
                var dir = level.Get(r, c);
                if (dir == Direction.None) continue;

                var p = Instantiate(pipelinePrefab);
                Vector3 facing = dir switch
                {
                    Direction.Down => down,
                    Direction.Up => -down,
                    Direction.Right => right,
                    _ => -right,
                };
                p.transform.rotation = Quaternion.LookRotation(facing, Vector3.up);
                grid.Place(p.gameObject, r, c, dir);
                p.Init(grid, r, c, dir);
            }
        }
    }
}
