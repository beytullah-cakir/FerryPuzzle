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
    }
}
