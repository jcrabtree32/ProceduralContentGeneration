using UnityEngine;

[SelectionBase]
public class WindowManager : MonoBehaviour
{
    public enum WindowType { Square, Triangle, Circle }

    public Transform mount;

    public Material glassMaterial;

    public WindowType startType = WindowType.Square;

    public bool randomizeTypeOnSpawn = false;

    public Vector2 squareSize = new Vector2(0.2f, 0.1f);
    public float triBase = 0.3f;
    public float triHeight = 0.1f;
    public float circleRadius = 0.08f;
    public int circleSides = 48;

    public bool randomizeColorOnSpawn = true;
    public Color minColor = new Color(0.3f, 0.5f, 1f, 0.3f);
    public Color maxColor = new Color(0.7f, 0.9f, 1f, 0.6f);
    public bool doubleSided = false;

    GameObject _current;

    void Start()
    {
        if (!mount) mount = transform;

        var type = startType;
        if (randomizeTypeOnSpawn) type = (WindowType)Random.Range(0, 3);

        Build(type);
    }

    void Update()
    {

    }

    public void Build(WindowType type)
    {
        ClearCurrent();

        _current = new GameObject($"Window_{type}");
        _current.transform.SetParent(mount, false);

        _current.transform.localPosition = Vector3.zero;
        _current.transform.localRotation = Quaternion.identity;

        var ls = mount.lossyScale;
        _current.transform.localScale = new Vector3(

            ls.x != 0 ? 1f / ls.x : 1f,
            ls.y != 0 ? 1f / ls.y : 1f,
            ls.z != 0 ? 1f / ls.z : 1f

        );

        Mesh m = null;
        switch (type)
        {
            case WindowType.Square: m = BuildSquare(squareSize.x, squareSize.y, doubleSided); break;
            case WindowType.Triangle: m = BuildTriangle(triBase, triHeight, doubleSided); break;
            case WindowType.Circle: m = BuildCircle(circleRadius, circleSides, doubleSided); break;
        }

        var mf = _current.AddComponent<MeshFilter>();
        var mr = _current.AddComponent<MeshRenderer>();
        mf.sharedMesh = m;
        if (glassMaterial) mr.sharedMaterial = glassMaterial;

        if (randomizeColorOnSpawn)
        {
            Color tint = new Color(
                Random.Range(minColor.r, maxColor.r),
                Random.Range(minColor.g, maxColor.g),

                Random.Range(minColor.b, maxColor.b),
                Random.Range(minColor.a, maxColor.a)
            );

            mr.material = new Material(glassMaterial);

            mr.material.color = tint;
        }

        if (type == WindowType.Square)
        {
            _current.transform.localPosition = new Vector3(-0.005f, 0.006f, -0.010f);
            _current.transform.localRotation = new Quaternion(0.2893484f, -0.1940119f, 0.06801907f, 0.9348851f);
            _current.transform.localScale = Vector3.one;
        }
        else if (type == WindowType.Triangle)
        {
            _current.transform.localPosition = new Vector3(0.012f, -0.007f, -0.020f);
            _current.transform.localRotation = new Quaternion(0.155283f, -0.23677f, 0.0473331f, 0.9579076f);
            _current.transform.localScale = Vector3.one;
        }
        else if (type == WindowType.Circle)
        {
            _current.transform.localPosition = new Vector3(0.002f, -0.008f, -0.006f);
            _current.transform.localRotation = new Quaternion(0.3233195f, -0.2190645f, 0.06173435f, 0.91851187f);
            _current.transform.localScale = Vector3.one;
        }
    }

    void ClearCurrent()
    {
        if (_current == null) return;
#if UNITY_EDITOR
        if (Application.isPlaying) Destroy(_current); else DestroyImmediate(_current);
#else
        Destroy(_current);
#endif
        _current = null;
    }


    Mesh BuildSquare(float w, float h, bool twoSided)
    {
        float hw = w * 0.5f, hh = h * 0.5f;
        var m = new Mesh { name = "SquarePlane" };

        var v = new Vector3[]
        {
            new(-hw,-hh,0), new(hw,-hh,0), new(hw,hh,0), new(-hw,hh,0)
        };

        var n = new Vector3[] { Vector3.forward, Vector3.forward, Vector3.forward, Vector3.forward };
        var uv = new Vector2[] { new(0, 0), new(1, 0), new(1, 1), new(0, 1) };

        if (!twoSided)
        {

            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv);
            m.SetTriangles(new int[] { 0, 2, 1, 0, 3, 2 }, 0, true);

        }
        else
        {

            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv);
            m.SetTriangles(new int[] { 0, 2, 1, 0, 3, 2, 1, 2, 0, 2, 3, 0 }, 0, true);

        }

        m.RecalculateBounds();
        return m;
    }

    Mesh BuildTriangle(float baseW, float height, bool twoSided)
    {
        float hb = baseW * 0.5f, hh = height * 0.5f;
        var m = new Mesh { name = "TrianglePlane" };

        var v = new Vector3[] { new(-hb, -hh, 0), new(hb, -hh, 0), new(0, hh, 0) };
        var n = new Vector3[] { Vector3.forward, Vector3.forward, Vector3.forward };
        var uv = new Vector2[] { new(0, 0), new(1, 0), new(0.5f, 1) };

        if (!twoSided)
        {
            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv);
            m.SetTriangles(new int[] { 0, 2, 1 }, 0, true);
        }
        else
        {
            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv);
            m.SetTriangles(new int[] { 0, 2, 1, 1, 2, 0 }, 0, true);
        }

        m.RecalculateBounds();

        return m;
    }

    Mesh BuildCircle(float r, int sides, bool twoSided)
    {
        sides = Mathf.Max(8, sides);
        var m = new Mesh { name = "CirclePlane" };

        var v = new Vector3[sides + 1];
        var n = new Vector3[sides + 1];
        var uv = new Vector2[sides + 1];

        v[0] = Vector3.zero; n[0] = Vector3.forward; uv[0] = new(0.5f, 0.5f);

        for (int i = 0; i < sides; i++)
        {
            float ang = (i / (float)sides) * Mathf.PI * 2f;
            float x = Mathf.Cos(ang) * r;

            float y = Mathf.Sin(ang) * r;

            v[i + 1] = new Vector3(x, y, 0);
            n[i + 1] = Vector3.forward;
            uv[i + 1] = new Vector2((x / (2f * r)) + 0.5f, (y / (2f * r)) + 0.5f);
        }

        // triangles
        int[] tri = new int[sides * (twoSided ? 6 : 3)];
        int t = 0;
        for (int i = 0; i < sides; i++)
        {
            int iNext = (i + 1) % sides;
            
            tri[t++] = 0; tri[t++] = i + 1; tri[t++] = iNext + 1;
            if (twoSided)
            {
                tri[t++] = 0; tri[t++] = iNext + 1; tri[t++] = i + 1;
            }
        }

        m.vertices = v; m.normals = n; m.uv = uv; m.triangles = tri;
        m.RecalculateBounds();
        return m;
    }
}
