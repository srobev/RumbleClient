using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// Drop on a GameObject instead of Image when you want a sprite-less, tintable box.
/// Supports corner radius and optional border.
[RequireComponent(typeof(RectTransform))]
public class RoundedRectGraphic : Graphic
{
    [SerializeField, Min(0)] float radius = 16f;
    [SerializeField, Min(0)] float border = 0f;
    [SerializeField] Color borderColor = new Color(1,1,1,0.15f);
    [Range(4,64)] public int segments = 12;

    public float Radius { get => radius; set { radius = Mathf.Max(0, value); SetVerticesDirty(); } }
    public float Border { get => border; set { border = Mathf.Max(0, value); SetVerticesDirty(); } }
    public Color BorderColor { get => borderColor; set { borderColor = value; SetVerticesDirty(); } }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        var rt = rectTransform;
        var rect = rt.rect;
        float r = Mathf.Min(radius, Mathf.Min(rect.width, rect.height) * 0.5f);

        // Build outer path (clockwise)
        var outer = BuildPath(rect, r);

        // Fill
        AddConvexPolygon(vh, outer, color);

        // Border (optional)
        if (border > 0f)
        {
            float rInner = Mathf.Max(0, r - border);
            var innerRect = new Rect(rect.x + border, rect.y + border, rect.width - 2*border, rect.height - 2*border);
            var inner = BuildPath(innerRect, rInner);
            AddRing(vh, outer, inner, borderColor);
        }
    }

    List<Vector2> BuildPath(Rect rect, float r)
    {
        var list = new List<Vector2>(segments * 4);
        // corners
        Vector2[] centers = {
            new(rect.xMax - r, rect.yMax - r), // TR
            new(rect.xMin + r, rect.yMax - r), // TL
            new(rect.xMin + r, rect.yMin + r), // BL
            new(rect.xMax - r, rect.yMin + r)  // BR
        };
        float[] start = { 0, 90, 180, 270 };
        for (int c=0; c<4; c++)
        {
            if (r <= 0.01f)
            {
                // square corners
                switch (c)
                {
                    case 0: list.Add(new(rect.xMax, rect.yMax)); break;
                    case 1: list.Add(new(rect.xMin, rect.yMax)); break;
                    case 2: list.Add(new(rect.xMin, rect.yMin)); break;
                    case 3: list.Add(new(rect.xMax, rect.yMin)); break;
                }
                continue;
            }
            for (int i=0; i<=segments; i++)
            {
                float a = Mathf.Deg2Rad * (start[c] + (i/(float)segments)*90f);
                list.Add(centers[c] + new Vector2(Mathf.Cos(a), Mathf.Sin(a))*r);
            }
        }
        return list;
    }

    void AddConvexPolygon(VertexHelper vh, List<Vector2> path, Color col)
    {
        int start = vh.currentVertCount;
        for (int i=0; i<path.Count; i++)
            vh.AddVert(new Vector3(path[i].x, path[i].y), col, Vector2.zero);
        for (int i=1; i<path.Count-1; i++)
            vh.AddTriangle(start, start+i, start+i+1);
    }

    void AddRing(VertexHelper vh, List<Vector2> outer, List<Vector2> inner, Color col)
    {
        int start = vh.currentVertCount;
        for (int i=0; i<outer.Count; i++) vh.AddVert(outer[i], col, Vector2.zero);
        for (int i=0; i<inner.Count; i++) vh.AddVert(inner[i], col, Vector2.zero);

        int n = Mathf.Min(outer.Count, inner.Count);
        for (int i=0; i<n; i++)
        {
            int i0 = start + i;
            int i1 = start + (i+1)%n;
            int j0 = start + n + i;
            int j1 = start + n + (i+1)%n;
            vh.AddTriangle(i0, i1, j1);
            vh.AddTriangle(i0, j1, j0);
        }
    }
}
