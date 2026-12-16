using System.Linq;
using NUnit.Framework;
using FerryPuzzle.Levels;

namespace FerryPuzzle.Levels.Tests
{
    public class LevelSolverTests
    {
        const int Rows = 8, Cols = 4;

        static Direction[] Empty() => new Direction[Rows * Cols];
        static void Set(Direction[] g, int r, int c, Direction d) => g[r * Cols + c] = d;

        [Test]
        public void EmptyGrid_IsSolvable_DepthZero()
        {
            var res = LevelSolver.Solve(Empty(), Rows, Cols);
            Assert.IsTrue(res.Solvable);
            Assert.AreEqual(0, res.Depth);
        }

        [Test]
        public void Down_BlockedByCellBelow()
        {
            var g = Empty();
            Set(g, 2, 1, Direction.Down);
            Set(g, 5, 1, Direction.Left);
            Assert.IsFalse(LevelSolver.IsPathClear(g, Rows, Cols, 2, 1));
            Assert.IsTrue(LevelSolver.IsPathClear(g, Rows, Cols, 5, 1));
        }

        [Test]
        public void Up_BlockedByCellAbove_ClearOtherwise()
        {
            var g = Empty();
            Set(g, 5, 2, Direction.Up);
            Assert.IsTrue(LevelSolver.IsPathClear(g, Rows, Cols, 5, 2));
            Set(g, 1, 2, Direction.Left);
            Assert.IsFalse(LevelSolver.IsPathClear(g, Rows, Cols, 5, 2));
        }

        [Test]
        public void UpDownFacingPair_IsLocked()
        {
            var g = Empty();
            Set(g, 3, 1, Direction.Down);
            Set(g, 4, 1, Direction.Up);
            Assert.IsFalse(LevelSolver.Solve(g, Rows, Cols).Solvable);
        }

        [Test]
        public void Generate_UsesAllFourDirections()
        {
            var seen = new System.Collections.Generic.HashSet<Direction>();
            for (int seed = 0; seed < 20; seed++)
                foreach (var d in LevelSolver.Generate(Rows, Cols, 16, 1, 99, seed).Cells) seen.Add(d);
            CollectionAssert.IsSupersetOf(seen, new[] { Direction.Up, Direction.Down, Direction.Left, Direction.Right });
        }

        [Test]
        public void Opposite_FlipsEveryDirection()
        {
            Assert.AreEqual(Direction.Up, LevelSolver.Opposite(Direction.Down));
            Assert.AreEqual(Direction.Down, LevelSolver.Opposite(Direction.Up));
            Assert.AreEqual(Direction.Right, LevelSolver.Opposite(Direction.Left));
            Assert.AreEqual(Direction.Left, LevelSolver.Opposite(Direction.Right));
            Assert.AreEqual(Direction.None, LevelSolver.Opposite(Direction.None));
        }

        [Test]
        public void CanFlip_RefusesFlipThatLocksLevel_AndLeavesGridUntouched()
        {
            var g = Empty();
            Set(g, 2, 0, Direction.Up);   // clear on its own
            Set(g, 5, 0, Direction.Up);   // waits for (2,0)
            // Flipping (2,0) to Down makes it face (5,0): both stuck forever.
            Assert.IsFalse(LevelSolver.CanFlip(g, Rows, Cols, 2, 0));
            Assert.AreEqual(Direction.Up, g[2 * Cols + 0]);
            // Flipping (5,0) to Down just sends it out the bottom.
            Assert.IsTrue(LevelSolver.CanFlip(g, Rows, Cols, 5, 0));
            Assert.IsFalse(LevelSolver.CanFlip(g, Rows, Cols, 3, 3)); // empty cell
        }

        [Test]
        public void FindClear_ReturnsAMovablePiece_OrMinusOne()
        {
            var g = Empty();
            Assert.AreEqual(-1, LevelSolver.FindClear(g, Rows, Cols));
            Set(g, 1, 0, Direction.Down);
            Set(g, 4, 0, Direction.Up);   // the two face each other: locked
            Assert.AreEqual(-1, LevelSolver.FindClear(g, Rows, Cols));
            Set(g, 6, 2, Direction.Right);
            Assert.AreEqual(6 * Cols + 2, LevelSolver.FindClear(g, Rows, Cols));
        }

        [Test]
        public void FirstBlocker_IsNearestInPath()
        {
            var g = Empty();
            Set(g, 1, 0, Direction.Down);
            Set(g, 4, 0, Direction.Left);  // nearest below
            Set(g, 6, 0, Direction.Right); // further below
            Assert.AreEqual(4 * Cols + 0, LevelSolver.FirstBlocker(g, Rows, Cols, 1, 0));

            Set(g, 2, 3, Direction.Left);
            Set(g, 2, 1, Direction.Up);
            Assert.AreEqual(2 * Cols + 1, LevelSolver.FirstBlocker(g, Rows, Cols, 2, 3));
        }

        [Test]
        public void FirstBlocker_ClearPath_IsMinusOne()
        {
            var g = Empty();
            Set(g, 0, 2, Direction.Up);
            Assert.AreEqual(-1, LevelSolver.FirstBlocker(g, Rows, Cols, 0, 2));
        }

        [Test]
        public void Right_ClearToEdge()
        {
            var g = Empty();
            Set(g, 0, 0, Direction.Right);
            Assert.IsTrue(LevelSolver.IsPathClear(g, Rows, Cols, 0, 0));
        }

        [Test]
        public void FacingPair_IsLocked()
        {
            var g = Empty();
            Set(g, 3, 1, Direction.Right);
            Set(g, 3, 2, Direction.Left);
            var res = LevelSolver.Solve(g, Rows, Cols);
            Assert.IsFalse(res.Solvable);
            CollectionAssert.Contains(res.StuckCells, 3 * Cols + 1);
            CollectionAssert.Contains(res.StuckCells, 3 * Cols + 2);
        }

        [Test]
        public void Chain_DepthCountsRounds()
        {
            var g = Empty();
            Set(g, 0, 0, Direction.Down);
            Set(g, 4, 0, Direction.Right);
            Set(g, 4, 1, Direction.Down);
            var res = LevelSolver.Solve(g, Rows, Cols);
            Assert.IsTrue(res.Solvable);
            Assert.AreEqual(3, res.Depth);
        }

        [Test]
        public void Solve_DoesNotMutateInput()
        {
            var g = Empty();
            Set(g, 3, 1, Direction.Right);
            Set(g, 6, 2, Direction.Down);
            var before = g.ToArray();
            LevelSolver.Solve(g, Rows, Cols);
            CollectionAssert.AreEqual(before, g);
        }

        [Test]
        public void Generate_HundredSeeds_AllSolvableWithCount()
        {
            for (int seed = 0; seed < 100; seed++)
            {
                var gen = LevelSolver.Generate(Rows, Cols, 16, 1, 99, seed);
                var res = LevelSolver.Solve(gen.Cells, Rows, Cols);
                Assert.AreEqual(16, gen.Placed, $"seed {seed}");
                Assert.AreEqual(16, gen.Cells.Count(d => d != Direction.None), $"seed {seed}");
                Assert.IsTrue(res.Solvable, $"seed {seed}");
                Assert.AreEqual(res.Depth, gen.Depth, $"seed {seed}");
            }
        }

        [Test]
        public void Generate_SameSeed_SameResult()
        {
            var a = LevelSolver.Generate(Rows, Cols, 16, 1, 99, 42);
            var b = LevelSolver.Generate(Rows, Cols, 16, 1, 99, 42);
            CollectionAssert.AreEqual(a.Cells, b.Cells);
        }

        [Test]
        public void Generate_CellsSizedToGrid()
        {
            Assert.AreEqual(Rows * Cols, LevelSolver.Generate(Rows, Cols, 10, 1, 99, 3).Cells.Length);
        }

        [Test]
        public void Generate_ImpossibleCount_TerminatesFlagged()
        {
            var gen = LevelSolver.Generate(Rows, Cols, 32, 1, 99, 7, maxAttempts: 20);
            Assert.IsTrue(LevelSolver.Solve(gen.Cells, Rows, Cols).Solvable);
            if (gen.Placed < 32) Assert.IsFalse(gen.MetTarget);
        }

        [Test]
        public void Generate_HighComplexity_ReachesDeepLevels()
        {
            for (int seed = 0; seed < 10; seed++)
            {
                var gen = LevelSolver.Generate(Rows, Cols, 16, 7, 99, seed, complexity: 1f);
                Assert.IsTrue(gen.MetTarget, $"seed {seed}: depth {gen.Depth}");
                Assert.GreaterOrEqual(gen.Depth, 7, $"seed {seed}");
                Assert.IsTrue(LevelSolver.Solve(gen.Cells, Rows, Cols).Solvable, $"seed {seed}");
            }
        }

        [Test]
        public void Generate_DepthTarget_RespectedWhenMet()
        {
            var gen = LevelSolver.Generate(Rows, Cols, 12, 3, 5, 1);
            if (gen.MetTarget) Assert.That(gen.Depth, Is.InRange(3, 5));
        }
    }
}
