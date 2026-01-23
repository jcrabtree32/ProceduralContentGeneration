using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class BezierTube : MonoBehaviour
{
    public Transform p0, p1, p2, p3;

    [Header("Tube Settings")]
    [Min(2)] public int curveSegments = 32;
    [Min(3)] public int radialSegments = 16;
    [Min(0.0001f)] public float radius = 0.35f;

    Mesh _mesh;
    Vector3 _p0Last, _p1Last, _p2Last, _p3Last;
    int _curveLast, _radialLast; float _radiusLast;

    void Awake()
    {
        EnsureMesh();
        RebuildIfNeeded(force: true);
    }

    void OnEnable()
    {
        EnsureMesh();
        if (!Application.isPlaying) RebuildIfNeeded(force: true);
    }

    void OnValidate()
    {
        EnsureMesh();
        RebuildIfNeeded(force: true);
    }

    public void BuildNow()
    {
        EnsureMesh();
        if (p0 == null || p1 == null || p2 == null || p3 == null) return;
        BuildBezierTubeInto(_mesh);
    }
    void Update()
    {
        if (Application.isPlaying) return;
        RebuildIfNeeded();
    }

    void EnsureMesh()
    {
        var mf = GetComponent<MeshFilter>();
        if (_mesh == null)
        {
            _mesh = new Mesh { name = "BezierTube (generated)" };
#if UNITY_EDITOR
            if (!Application.isPlaying) _mesh.hideFlags = HideFlags.DontSave;
#endif
            mf.sharedMesh = _mesh;
        }
        else if (mf.sharedMesh != _mesh)
        {
            mf.sharedMesh = _mesh;
        }
    }

    void RebuildIfNeeded(bool force = false)
    {
        if (p0 == null || p1 == null || p2 == null || p3 == null) return;

        bool changed =
            force ||
            _p0Last != p0.localPosition ||
            _p1Last != p1.localPosition ||
            _p2Last != p2.localPosition ||
            _p3Last != p3.localPosition ||
            _curveLast != curveSegments ||
            _radialLast != radialSegments ||

            Mathf.Abs(_radiusLast - radius) > 1e-6f;

        if (!changed) return;

        _p0Last = p0.localPosition;
        _p1Last = p1.localPosition;
        _p2Last = p2.localPosition;
        _p3Last = p3.localPosition;
        _curveLast = curveSegments;
        _radialLast = radialSegments;
        _radiusLast = radius;

        BuildBezierTubeInto(_mesh);
    }

    void OnDestroy()
    {
        if (_mesh != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) DestroyImmediate(_mesh);
            else Destroy(_mesh);
#else
            Destroy(_mesh);
#endif
        }
    }


    void BuildBezierTubeInto(Mesh mesh)
    {
        Vector3 a = p0.localPosition, b = p1.localPosition, c = p2.localPosition, d = p3.localPosition;

        int ringCount = curveSegments + 1;
        int outerCount = ringCount * radialSegments;

        int vertCount = outerCount + 2;

        var vertices = new Vector3[vertCount];
        var normals = new Vector3[vertCount];
        var uvs = new Vector2[vertCount];

        var centers = new Vector3[ringCount];
        var tangents = new Vector3[ringCount];

        for (int i = 0; i < ringCount; i++)
        {

            float t = (float)i / curveSegments;
            centers[i] = BezierPoint(t, a, b, c, d);
            tangents[i] = BezierTangent(t, a, b, c, d);

        }

        var Ns = new Vector3[ringCount];
        var Bs = new Vector3[ringCount];
        BuildFrames(centers, tangents, Ns, Bs);

        for (int i = 0; i < ringCount; i++)
        {
            Vector3 P = centers[i], N = Ns[i], B = Bs[i];
            for (int j = 0; j < radialSegments; j++)
            {
                float theta = (float)j / radialSegments * Mathf.PI * 2f;
                Vector3 offset = N * (Mathf.Cos(theta) * radius) + B * (Mathf.Sin(theta) * radius);
                int idx = i * radialSegments + j;

                vertices[idx] = P + offset;
                normals[idx] = offset.normalized; // outward
                uvs[idx] = new Vector2((float)j / radialSegments, (float)i / curveSegments);
            }
        }

        int startCenter = outerCount + 0;
        int endCenter = outerCount + 1;
        Vector3 Tstart = tangents[0];
        Vector3 Tend = tangents[ringCount - 1];

        vertices[startCenter] = centers[0];
        normals[startCenter] = -Tstart;
        uvs[startCenter] = new Vector2(0.5f, 0f);

        vertices[endCenter] = centers[ringCount - 1];
        normals[endCenter] = Tend;
        uvs[endCenter] = new Vector2(0.5f, 1f);

        int wallTris = curveSegments * radialSegments * 2;
        int capTris = 2 * radialSegments; 

        int[] tris = new int[(wallTris + capTris) * 3];
        int tIndex = 0;

        for (int i = 0; i < curveSegments; i++)
        {
            int ringStart = i * radialSegments;
            int nextRingStart = (i + 1) * radialSegments;

            for (int j = 0; j < radialSegments; j++)
            {

                int jNext = (j + 1) % radialSegments;
                int a0 = ringStart + j;
                int b0 = nextRingStart + j;
                int c0 = nextRingStart + jNext;
                int d0 = ringStart + jNext;

                // outward (clockwise when seen from outside)
                tris[tIndex++] = a0; tris[tIndex++] = c0; tris[tIndex++] = b0;
                tris[tIndex++] = a0; tris[tIndex++] = d0; tris[tIndex++] = c0;

            }
        }


        for (int j = 0; j < radialSegments; j++)
        {
            int jNext = (j + 1) % radialSegments;
            tris[tIndex++] = startCenter;
            tris[tIndex++] = jNext;
            tris[tIndex++] = j;
        }


        int endRingStart = (ringCount - 1) * radialSegments;
        for (int j = 0; j < radialSegments; j++)
        {
            int jNext = (j + 1) % radialSegments;
            tris[tIndex++] = endCenter;
            tris[tIndex++] = endRingStart + j;
            tris[tIndex++] = endRingStart + jNext;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.normals = normals;

        mesh.uv = uvs;
        mesh.triangles = tris;

        mesh.RecalculateBounds();
    }


    static Vector3 BezierPoint(float t, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {

        float u = 1f - t, uu = u * u, uuu = uu * u, tt = t * t, ttt = tt * t;
        return uuu * a + 3f * uu * t * b + 3f * u * tt * c + ttt * d;
    }

    static Vector3 BezierTangent(float t, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {

        float u = 1f - t, uu = u * u, tt = t * t;
        Vector3 dP = 3f * uu * (b - a) + 6f * u * t * (c - b) + 3f * tt * (d - c);
        return dP.sqrMagnitude > 0 ? dP.normalized : Vector3.forward;
    }

    static void BuildFrames(Vector3[] centers, Vector3[] tangents, Vector3[] Ns, Vector3[] Bs)
    {

        int n = centers.Length;
        Vector3 T0 = tangents[0];
        Vector3 refUp = Mathf.Abs(Vector3.Dot(T0, Vector3.up)) > 0.9f ? Vector3.right : Vector3.up;
        Vector3 N0 = (refUp - Vector3.Dot(refUp, T0) * T0).normalized;
        Vector3 B0 = Vector3.Cross(T0, N0).normalized;
        Ns[0] = N0; Bs[0] = B0;

        for (int i = 1; i < n; i++)
        {

            Vector3 TiPrev = tangents[i - 1], Ti = tangents[i];
            Vector3 v = Vector3.Cross(TiPrev, Ti);
            float s = v.magnitude;

            if (s < 1e-6f) { Ns[i] = Ns[i - 1]; Bs[i] = Bs[i - 1]; }
            else
            {

                float c = Vector3.Dot(TiPrev, Ti);
                Vector3 axis = v / s;
                Vector3 Nprev = Ns[i - 1];

                Vector3 Nnew = Nprev * c + Vector3.Cross(axis, Nprev) * s + axis * Vector3.Dot(axis, Nprev) * (1 - c);
                Vector3 Bnew = Vector3.Cross(Ti, Nnew).normalized;
                Nnew = Vector3.Cross(Bnew, Ti).normalized;

                Ns[i] = Nnew; Bs[i] = Bnew;
            }
        }
    }
}
