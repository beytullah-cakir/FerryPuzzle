using FerryPuzzle.Levels;
using UnityEngine;
using UnityEngine.SceneManagement;

// Spawns the pipes of the current level onto the grid. All levels share one scene:
// Clearing the grid advances the index; reloading this scene (NextLevel or Play from the menu) builds the next layout.
public class LevelLoader : MonoBehaviour
{
    public LevelData[] levels; // played in this order; level-1 first
    public Pipeline[] pipelinePrefabs; // each row gets one of these, picked at random per level
    public FerryGrid grid;

    static int current; // survives scene reloads; Boot loads the saved value when the game starts

    const string LevelKey = "level"; // 0-based index of the level to play next

    public static int CurrentLevel => current + 1; // 1-based, for the UI

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnGameStart() => current = 0; // also when Enter Play Mode skips domain reload

    // Boot calls this once the CrazyGames SDK is ready, so the save comes from its Data module.
    public static void LoadProgress() => current = Mathf.Max(0, CrazyGamesBridge.GetInt(LevelKey, 0));

    bool completed;

    // Runs when the grid is cleared, so progress counts however the player leaves the scene.
    // After the last level it starts again from the first.
    public void CompleteLevel()
    {
        if (completed) return; // once per level, even if NextLevel is also pressed
        completed = true;
        current = (current + 1) % levels.Length;
        CrazyGamesBridge.SetInt(LevelKey, current);
        CrazyGamesBridge.GameplayStop();
    }

    // For the "next level" button: reloads this scene with the next layout.
    public void NextLevel()
    {
        CompleteLevel();
        SceneTransition.Load(SceneManager.GetActiveScene().buildIndex);
    }

    // Shuffles the prefab list and gives each row a different one. With fewer prefabs than rows they repeat.
    Pipeline[] PickRowPrefabs(int rows)
    {
        var pool = (Pipeline[])pipelinePrefabs.Clone();
        for (int i = pool.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }
        var picked = new Pipeline[rows];
        for (int r = 0; r < rows; r++) picked[r] = pool[r % pool.Length];
        return picked;
    }

    void Start()
    {
        if (levels == null || levels.Length == 0 || !grid || pipelinePrefabs == null || pipelinePrefabs.Length == 0)
        {
            return;
        }
        grid.OnCleared.AddListener(CompleteLevel);
        current %= levels.Length; // a save from a build with more levels
        var level = levels[current];
        if (!level)
        {
            return;
        }
        if (level.cells == null || level.cells.Length != level.rows * level.cols)
        {
            return;
        }
        if (level.rows != grid.Rows || level.cols != grid.Cols)
        {
            return;
        }

        var check = LevelSolver.Solve(level.cells, level.rows, level.cols);
        if (!check.Solvable)
        {
            var stuck = string.Join(", ", check.StuckCells.ConvertAll(i => $"({i / level.cols},{i % level.cols})"));
        }

        var rowPrefabs = PickRowPrefabs(level.rows);

        Vector3 down = grid.CellStep(1, 0).normalized;
        Vector3 right = grid.CellStep(0, 1).normalized;

        for (int r = 0; r < level.rows; r++)
        {
            for (int c = 0; c < level.cols; c++)
            {
                var dir = level.Get(r, c);
                if (dir == Direction.None) continue;

                var p = Instantiate(rowPrefabs[r]);
                Vector3 facing = dir switch
                {
                    Direction.Down => down,
                    Direction.Up => -down,
                    Direction.Right => right,
                    _ => -right,
                };
                p.transform.rotation = Quaternion.LookRotation(facing, Vector3.up);
                grid.Place(p.gameObject, r, c, dir);
                p.Init(grid, r, c);
            }
        }
        CrazyGamesBridge.GameplayStart();
    }
}
