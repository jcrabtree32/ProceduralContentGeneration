using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class CabTrapezoidMesh : MonoBehaviour
{
    [Header("Size")]
    [Min(0.01f)] public float length = 1.2f;
    [Min(0.01f)] public float height = 0.8f;
    [Min(0.01f)] public float bottomWidth = 1.0f;
    [Min(0.01f)] public float topWidth = 0.6f;

    private MeshFilter mf;
    private Mesh mesh;

    private void OnEnable()
    {
        EnsureMesh();
        Generate();
    }

    private void Awake()
    {
        EnsureMesh();
        Generate();
    }

    private void OnValidate()
    {
        if (mf == null) mf = GetComponent<MeshFilter>();
        if (mf != null && mf.sharedMesh != null && mf.sharedMesh.name == "CabTrapezoidMesh")
        {
            mesh = mf.sharedMesh;
            Generate();
        }
    }

    private void EnsureMesh()
    {
        if (mf == null) mf = GetComponent<MeshFilter>();

        if (mf.sharedMesh == null || mf.sharedMesh.name != "CabTrapezoidMesh")
        {
            mesh = new Mesh();
            mesh.name = "CabTrapezoidMesh";
            mf.sharedMesh = mesh;
        }
        else
        {
            mesh = mf.sharedMesh;
        }
    }

    private void Generate()
    {
        if (mesh == null) return;

        float l = Mathf.Max(0.01f, length);
        float h = Mathf.Max(0.01f, height);
        float bw = Mathf.Max(0.01f, bottomWidth);
        float tw = Mathf.Max(0.01f, topWidth);

        tw = Mathf.Min(tw, bw);

        float halfL = l * 0.5f;
        float halfBW = bw * 0.5f;
        float halfTW = tw * 0.5f;

        Vector3[] v = new Vector3[8];

        v[0] = new Vector3(-halfBW, 0f, -halfL);
        v[1] = new Vector3(halfBW, 0f, -halfL);
        v[2] = new Vector3(halfBW, 0f, halfL);
        v[3] = new Vector3(-halfBW, 0f, halfL);

        // Top (y = h): narrow
        v[4] = new Vector3(-halfTW, h, -halfL);
        v[5] = new Vector3(halfTW, h, -halfL);
        v[6] = new Vector3(halfTW, h, halfL);
        v[7] = new Vector3(-halfTW, h, halfL);

        int[] tris = new int[]
        {
            0, 1, 2,
            0, 2, 3,

            4, 6, 5,
            4, 7, 6,

            3, 2, 6,
            3, 6, 7,

            0, 5, 1,
            0, 4, 5,

            0, 3, 7,
            0, 7, 4,

            1, 6, 2,
            1, 5, 6
        };

        Vector2[] uv = new Vector2[8];

        uv[0] = new Vector2(0, 0);
        uv[1] = new Vector2(1, 0);
        uv[2] = new Vector2(1, 1);
        uv[3] = new Vector2(0, 1);
        uv[4] = new Vector2(0, 0);
        uv[5] = new Vector2(1, 0);
        uv[6] = new Vector2(1, 1);
        uv[7] = new Vector2(0, 1);

        mesh.Clear();
        mesh.vertices = v;
        mesh.triangles = tris;
        mesh.uv = uv;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
