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

    public struct GenerateResult
    {
        public Direction[] Cells;
        public int Placed;
        public int Depth;
        public int Seed;       // the seed that produced this result, for reproducing it
        public bool MetTarget; // false: fewer passengers than asked or depth outside the range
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

        static readonly Direction[] ExitDirections = { Direction.Down, Direction.Left, Direction.Right };

        // Reverse placement: each passenger is added only if its path is clear at that moment,
        // so tapping them in reverse placement order always works. Every result is solvable.
        public static GenerateResult Generate(int rows, int cols, int passengerCount, int minDepth, int maxDepth,
            int seed, int maxAttempts = 200)
        {
            GenerateResult best = default;
            bool hasBest = false;
            var candidates = new List<(int cell, Direction dir)>();

            for (int a = 0; a < maxAttempts; a++)
            {
                var rng = new System.Random(seed + a);
                var cells = new Direction[rows * cols];
                int placed = 0;
                while (placed < passengerCount)
                {
                    candidates.Clear();
                    for (int i = 0; i < cells.Length; i++)
                    {
                        if (cells[i] != Direction.None) continue;
                        foreach (var d in ExitDirections)
                        {
                            cells[i] = d;
                            if (IsPathClear(cells, rows, cols, i / cols, i % cols)) candidates.Add((i, d));
                        }
                        cells[i] = Direction.None;
                    }
                    if (candidates.Count == 0) break;
                    var pick = candidates[rng.Next(candidates.Count)];
                    cells[pick.cell] = pick.dir;
                    placed++;
                }

                var solved = Solve(cells, rows, cols);
                if (!solved.Solvable) throw new System.InvalidOperationException("Generator produced a locked level.");

                var result = new GenerateResult
                {
                    Cells = cells, Placed = placed, Depth = solved.Depth, Seed = seed + a,
                    MetTarget = placed == passengerCount && solved.Depth >= minDepth && solved.Depth <= maxDepth
                };
                if (result.MetTarget) return result;
                if (!hasBest || IsBetter(result, best, minDepth, maxDepth)) { best = result; hasBest = true; }
            }
            return best;
        }

        static bool IsBetter(GenerateResult x, GenerateResult y, int minDepth, int maxDepth)
        {
            if (x.Placed != y.Placed) return x.Placed > y.Placed;
            return DepthMiss(x.Depth, minDepth, maxDepth) < DepthMiss(y.Depth, minDepth, maxDepth);
        }

        static int DepthMiss(int depth, int min, int max) => depth < min ? min - depth : depth > max ? depth - max : 0;
    }
}
