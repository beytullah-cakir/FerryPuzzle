using UnityEditor;
using UnityEngine;

namespace FerryPuzzle.Levels.Editor
{
    [CustomEditor(typeof(LevelData))]
    public class LevelDataEditor : UnityEditor.Editor
    {
        int passengerCount = 16;
        int minDepth = 1;
        int maxDepth = 99;
        int seed; // 0 = random
        float complexity = 0.8f;
        string generateWarning;

        static readonly string[] Labels = { "", "↓", "←", "→", "↑" };

        public override void OnInspectorGUI()
        {
            var level = (LevelData)target;

            EditorGUI.BeginChangeCheck();
            int rows = EditorGUILayout.IntField("Rows", level.rows);
            int cols = EditorGUILayout.IntField("Cols", level.cols);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(level, "Resize Level");
                level.rows = Mathf.Max(1, rows);
                level.cols = Mathf.Max(1, cols);
                System.Array.Resize(ref level.cells, level.rows * level.cols);
                EditorUtility.SetDirty(level);
            }
            if (level.cells == null || level.cells.Length != level.rows * level.cols)
            {
                // A fresh asset can start with a stale array length; fix it instead of hiding the grid.
                Undo.RecordObject(level, "Fix Level Cells");
                System.Array.Resize(ref level.cells, level.rows * level.cols);
                EditorUtility.SetDirty(level);
            }

            var result = LevelSolver.Solve(level.cells, level.rows, level.cols);
            DrawGrid(level, result);
            DrawValidation(level, result);
            DrawGenerate(level);
        }

        void DrawGrid(LevelData level, SolveResult result)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Grid (top row = screen top)", EditorStyles.boldLabel);
            var oldBg = GUI.backgroundColor;
            for (int r = 0; r < level.rows; r++)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                for (int c = 0; c < level.cols; c++)
                {
                    int i = r * level.cols + c;
                    GUI.backgroundColor = result.StuckCells.Contains(i) ? Color.red : oldBg;
                    if (GUILayout.Button(Labels[(int)level.cells[i]], GUILayout.Width(36), GUILayout.Height(36)))
                    {
                        Undo.RecordObject(level, "Edit Level Cell");
                        level.cells[i] = (Direction)(((int)level.cells[i] + 1) % Labels.Length);
                        EditorUtility.SetDirty(level);
                    }
                }
                GUI.backgroundColor = oldBg;
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndHorizontal();
            }
        }

        static void DrawValidation(LevelData level, SolveResult result)
        {
            int passengers = 0;
            foreach (var d in level.cells) if (d != Direction.None) passengers++;
            if (result.Solvable)
                EditorGUILayout.HelpBox($"Solvable, depth {result.Depth}, {passengers} passengers", MessageType.Info);
            else
                EditorGUILayout.HelpBox($"LOCKED: {result.StuckCells.Count} passengers can never leave (red)", MessageType.Error);
        }

        void DrawGenerate(LevelData level)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Generate", EditorStyles.boldLabel);
            passengerCount = EditorGUILayout.IntSlider("Passengers", passengerCount, 1, level.rows * level.cols);
            complexity = EditorGUILayout.Slider(
                new GUIContent("Complexity", "0 = random placement, 1 = always build the longest dependency chain"),
                complexity, 0f, 1f);
            minDepth = EditorGUILayout.IntField(
                new GUIContent("Min Depth", "Taps that must happen in order; raise for harder levels (6-10 is hard)"), minDepth);
            maxDepth = EditorGUILayout.IntField("Max Depth", maxDepth);
            seed = EditorGUILayout.IntField("Seed (0 = random)", seed);

            if (GUILayout.Button("Generate"))
            {
                int s = seed != 0 ? seed : System.Environment.TickCount;
                var gen = LevelSolver.Generate(level.rows, level.cols, passengerCount, minDepth, maxDepth, s,
                    complexity: complexity);
                Undo.RecordObject(level, "Generate Level");
                level.cells = gen.Cells;
                EditorUtility.SetDirty(level);
                generateWarning = gen.MetTarget
                    ? null
                    : $"Target not met: placed {gen.Placed}/{passengerCount}, depth {gen.Depth} (seed {gen.Seed})";
            }
            if (generateWarning != null) EditorGUILayout.HelpBox(generateWarning, MessageType.Warning);
        }
    }
}
