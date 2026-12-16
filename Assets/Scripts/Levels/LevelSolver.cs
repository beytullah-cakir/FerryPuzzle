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
    // Cells are indexed r * cols + c; r = 0 is the screen top, r = rows - 1 the screen bottom.
    public static class LevelSolver
    {
        public static bool IsPathClear(Direction[] cells, int rows, int cols, int r, int c) =>
            cells[r * cols + c] != Direction.None && FirstBlocker(cells, rows, cols, r, c) < 0;

        // Index of the nearest occupied cell in the piece's exit path, or -1 if the path is clear.
        public static int FirstBlocker(Direction[] cells, int rows, int cols, int r, int c)
        {
            int dr = 0, dc = 0;
            switch (cells[r * cols + c])
            {
                case Direction.Down: dr = 1; break;
                case Direction.Up: dr = -1; break;
                case Direction.Left: dc = -1; break;
                case Direction.Right: dc = 1; break;
                default: return -1;
            }
            for (int i = r + dr, j = c + dc; i >= 0 && i < rows && j >= 0 && j < cols; i += dr, j += dc)
                if (cells[i * cols + j] != Direction.None) return i * cols + j;
            return -1;
        }

        public static Direction Opposite(Direction d) => d switch
        {
            Direction.Down => Direction.Up,
            Direction.Up => Direction.Down,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => Direction.None,
        };

        // True if turning the piece at (r, c) around keeps the level solvable. Does not modify cells.
        public static bool CanFlip(Direction[] cells, int rows, int cols, int r, int c)
        {
            int i = r * cols + c;
            if (cells[i] == Direction.None) return false;
            var copy = (Direction[])cells.Clone();
            copy[i] = Opposite(copy[i]);
            return Solve(copy, rows, cols).Solvable;
        }

        // Index of a piece that can leave right now, or -1.
        public static int FindClear(Direction[] cells, int rows, int cols)
        {
            for (int i = 0; i < cells.Length; i++)
                if (IsPathClear(cells, rows, cols, i / cols, i % cols)) return i;
            return -1;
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

        static readonly Direction[] ExitDirections = { Direction.Down, Direction.Left, Direction.Right, Direction.Up };

        // Reverse placement: each passenger is added only if its path is clear at that moment,
        // so tapping them in reverse placement order always works. Every result is solvable.
        // complexity (0..1): chance that each placement picks the move that deepens the dependency chain most
        // instead of a random one. Higher values give deeper levels (more forced ordering).
        public static GenerateResult Generate(int rows, int cols, int passengerCount, int minDepth, int maxDepth,
            int seed, int maxAttempts = 200, float complexity = 0f)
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
                    var pick = rng.NextDouble() < complexity
                        ? DeepestCandidate(cells, rows, cols, candidates, rng)
                        : candidates[rng.Next(candidates.Count)];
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

        // Candidate whose placement gives the largest Solve depth; ties broken at random.
        static (int cell, Direction dir) DeepestCandidate(Direction[] cells, int rows, int cols,
            List<(int cell, Direction dir)> candidates, System.Random rng)
        {
            int bestDepth = -1, ties = 0;
            (int cell, Direction dir) best = candidates[0];
            foreach (var cand in candidates)
            {
                cells[cand.cell] = cand.dir;
                int depth = Solve(cells, rows, cols).Depth;
                cells[cand.cell] = Direction.None;
                if (depth > bestDepth) { bestDepth = depth; best = cand; ties = 1; }
                else if (depth == bestDepth && rng.Next(++ties) == 0) best = cand; // reservoir pick among ties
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
