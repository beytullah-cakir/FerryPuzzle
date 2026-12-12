using UnityEngine;

namespace FerryPuzzle.Levels
{
    // One puzzle layout. Cells are indexed r * cols + c, row 0 at the closed top end.
    [CreateAssetMenu(menuName = "FerryPuzzle/Level")]
    public class LevelData : ScriptableObject
    {
        public int rows = 8;
        public int cols = 4;
        public Direction[] cells = new Direction[8 * 4];

        public Direction Get(int r, int c) => cells[r * cols + c];

        void OnValidate()
        {
            rows = Mathf.Max(1, rows);
            cols = Mathf.Max(1, cols);
            if (cells == null || cells.Length != rows * cols)
                System.Array.Resize(ref cells, rows * cols);
        }
    }
}
