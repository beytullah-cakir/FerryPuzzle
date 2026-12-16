using UnityEngine;

// Crane rope length: stretches Rope (a 1 m mesh hanging from its top) and keeps Magnet at its end.
// Put on the CraneMagnet root from CraneMagnet.blend; set Length from the editor or from code.
[ExecuteAlways]
public class CraneRope : MonoBehaviour
{
    [SerializeField] Transform rope;
    [SerializeField] Transform magnet;
    [SerializeField, Min(0.1f)] float length = 3f;

    public float Length
    {
        get => length;
        set { length = Mathf.Max(0.1f, value); Apply(); }
    }

    void OnValidate() => Apply();

    void Apply()
    {
        if (rope == null || magnet == null) return;

        Vector3 down = magnet.localPosition - rope.localPosition;
        if (down.sqrMagnitude < 1e-8f) return;
        down.Normalize();

        // The importer may rotate the rope (Blender Z-up), so find which local axis runs along it.
        int axis = 0;
        float best = 0f;
        for (int i = 0; i < 3; i++)
        {
            Vector3 a = Vector3.zero;
            a[i] = 1f;
            float d = Mathf.Abs(Vector3.Dot(rope.localRotation * a, down));
            if (d > best) { best = d; axis = i; }
        }

        // shortcut: assumes the import scale is uniform across the rope's other two axes.
        Vector3 s = rope.localScale;
        float unit = s[(axis + 1) % 3];
        s[axis] = length * unit;
        rope.localScale = s;
        magnet.localPosition = rope.localPosition + down * length;
    }
}
