using System.Collections.Generic;

namespace FerryPuzzle.Levels
{
    public readonly struct SolveResult
    {
        public readonly bool Solvable;
        public readonly int Depth;           // greedy rounds needed to clear the deck
        public readonly List<int> StuckCells; // cell indices (r * cols + c) that can never leave

        public SolveResult(bool solvable, int depth, List<int> stuckCells)
        {
            Solvable = solvable;
            Depth = depth;
            StuckCells = stuckCells;
        }
    }

    // Pure puzzle rules, shared by the editor generator and the runtime tap check.
    // Cells are indexed r * cols + c; r = 0 is the closed top end, r = rows - 1 the screen bottom.
    public static class LevelSolver
    {
        public static bool IsPathClear(Direction[] cells, int rows, int cols, int r, int c)
        {
            switch (cells[r * cols + c])
            {
                case Direction.Down:
                    for (int i = r + 1; i < rows; i++) if (cells[i * cols + c] != Direction.None) return false;
                    return true;
                case Direction.Left:
                    for (int j = c - 1; j >= 0; j--) if (cells[r * cols + j] != Direction.None) return false;
                    return true;
                case Direction.Right:
                    for (int j = c + 1; j < cols; j++) if (cells[r * cols + j] != Direction.None) return false;
                    return true;
                default:
                    return false;
            }
        }

        // Leaving never blocks anyone, so removing every free passenger round by round is complete:
        // if this clears the deck, any order of valid taps does too.
        public static SolveResult Solve(Direction[] cells, int rows, int cols)
        {
            var grid = (Direction[])cells.Clone();
            var free = new List<int>();
            int depth = 0;
            while (true)
            {
                free.Clear();
                for (int i = 0; i < grid.Length; i++)
                    if (grid[i] != Direction.None && IsPathClear(grid, rows, cols, i / cols, i % cols)) free.Add(i);
                if (free.Count == 0) break;
                foreach (int i in free) grid[i] = Direction.None;
                depth++;
            }

            var stuck = new List<int>();
            for (int i = 0; i < grid.Length; i++) if (grid[i] != Direction.None) stuck.Add(i);
            return new SolveResult(stuck.Count == 0, depth, stuck);
        }
    }
}
