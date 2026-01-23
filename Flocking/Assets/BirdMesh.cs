using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]

public class BirdProceduralMesh : MonoBehaviour
{
    [Header("Body")]
    public float bodyLength = 0.8f;
    public float bodyWidth = 0.4f;
    public float bodyHeight = 0.25f;

    [Header("Nose")]
    public float noseLength = 0.3f;

    [Header("Wings")]
    public float wingSpan = 0.5f;

    [Header("Tail")]
    public float tailWidth = 0.3f;
    public float tailHeight = 0.25f;
    public float tailLength = 0.25f;

    Mesh mesh;

    public Material bodyMaterial;
    public Material noseMaterial;

    void OnEnable()
    {
        BuildMesh();
    }

    void OnValidate()
    {
        BuildMesh();
    }

    void BuildMesh()
    {
        var mf = GetComponent<MeshFilter>();
        if (mesh == null)
            mesh = new Mesh();

        mesh.Clear();
        mesh.name = "ProceduralBird";

        Vector3[] verts = new Vector3[18];

        Vector3[] cube =
        {
            new Vector3(0, 0, 0),
            new Vector3(1, 0, 0),
            new Vector3(1, 1, 0),
            new Vector3(0, 1, 0),
            new Vector3(0, 1, 1),
            new Vector3(1, 1, 1),
            new Vector3(1, 0, 1),
            new Vector3(0, 0, 1),
        };

        Vector3 center = new Vector3(0.5f, 0.5f, 0.5f);
        Vector3 bodyScale = new Vector3(bodyWidth, bodyHeight, bodyLength);

        for (int i = 0; i < 8; i++)
        {
            Vector3 v = cube[i] - center;
            v = Vector3.Scale(v, bodyScale);
            verts[i] = v;
        }

        float halfLength = bodyLength * 0.5f;
        float halfWidth = bodyWidth * 0.5f;

        Vector3 frontCenter = (verts[4] + verts[5] + verts[6] + verts[7]) * 0.25f;
        float noseDrop = -bodyHeight * 0.55f;
        verts[8] = frontCenter + new Vector3(0f, noseDrop, noseLength);

        verts[9] = new Vector3(halfWidth, 0f, -bodyLength * 0.25f);
        verts[10] = new Vector3(halfWidth, 0f, bodyLength * 0.25f);
        verts[11] = new Vector3(halfWidth + wingSpan, 0f, 0f);

        verts[12] = new Vector3(-halfWidth, 0f, -bodyLength * 0.25f);
        verts[13] = new Vector3(-halfWidth, 0f, bodyLength * 0.25f);
        verts[14] = new Vector3(-halfWidth - wingSpan, 0f, 0f);

        float backZ = -halfLength;
        verts[15] = new Vector3(-tailWidth * 0.5f, 0f, backZ);
        verts[16] = new Vector3(tailWidth * 0.5f, 0f, backZ);
        verts[17] = new Vector3(0f, tailHeight, backZ - tailLength);

        int[] tris = new int[]
        {

            0, 2, 1,
            0, 3, 2,

            2, 3, 4,
            2, 4, 5,

            1, 2, 5,
            1, 5, 6,

            0, 7, 4,
            0, 4, 3,

            5, 4, 7,
            5, 7, 6,

            0, 6, 7,
            0, 1, 6,

            4, 5, 8,
            5, 6, 8,
            6, 7, 8,
            7, 4, 8,

            9, 10, 11,

            12, 14, 13,

            15, 16, 17
        };

        int[] bodyTris = new int[]
        {
        0,2,1, 0,3,2,
        2,3,4, 2,4,5,
        1,2,5, 1,5,6,
        0,7,4, 0,4,3,
        5,4,7, 5,7,6,
        0,6,7, 0,1,6,

        9,10,11,
        12,14,13,

        15,16,17
        };

        int[] noseTris = new int[]
        {
            5, 4, 8,
            6, 5, 8,
            7, 6, 8,
            4, 7, 8
        };

        mesh.vertices = verts;

        mesh.subMeshCount = 2;
        mesh.SetTriangles(bodyTris, 0);
        mesh.SetTriangles(noseTris, 1);

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        mf.sharedMesh = mesh;

        var mr = GetComponent<MeshRenderer>();

        if (mr.sharedMaterials == null || mr.sharedMaterials.Length == 0)
        {
            mr.sharedMaterials = new Material[]
            {
                bodyMaterial,
                noseMaterial
            };
        }
    }
}
