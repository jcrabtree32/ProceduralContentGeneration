using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProceduralTree : MonoBehaviour
{
    public float length = 3f;
    public float radius = 0.2f;

    [Header("Bark Texture")]
    public Texture2D cherryLogTexture;
    public Vector2 barkTiling = new Vector2(2f, 4f);

    private Material barkMaterial;

    [Header("Order 2")]
    public int branchSamples = 8;
    public float branchChance = 0.6f;
    public float branchMinLen = 1f;
    public float branchMaxLen = 1.5f;
    public float branchRadius = 0.1f;
    public int seed = 0;
    public float minBranchAngle = 25f;
    public float maxBranchAngle = 45f;

    [Header("Order 2 spawn start")]
    public float order2StartHeight = 1.2f;
    public float endMargin = 0.1f;

    [Header("Order 3")]
    public float thirdMinRadius = 0.02f;
    public float thirdMaxRadius = 0.07f;
    public float thirdMinLen = 0.5f;
    public float thirdMaxLen = 1f;

    public bool usePhyllotaxis = true;
    public float goldenAngleDeg = 137.50776f;
    public float azimuth = 8f;

    [Header("Blossom Settings")]
    public bool useCherryBlossoms = true;
    public Color blossomColor = new Color(1.0f, 0.75f, 0.84f, 0.9f);

    // store node endpoints for all the spawned segemnts, *internodes*
    public class Segment { public Vector3 start, end; public int order; }
    public List<Segment> spawnedSegments = new List<Segment>();

    public Vector3 bottomNode;
    public Vector3 topNode;

    // Start is called before the first frame update
    void Start()
    {

        Random.InitState(seed);
        MeshFilter mf = gameObject.GetComponent<MeshFilter>();
        if (mf == null) mf = gameObject.AddComponent<MeshFilter>();

        MeshRenderer mr = gameObject.GetComponent<MeshRenderer>();
        if (mr == null) mr = gameObject.AddComponent<MeshRenderer>();

        bottomNode = Vector3.zero;
        topNode = Vector3.up * length;

        Mesh trunk = createTreeMesh(bottomNode, topNode, radius);
        trunk.name = "TrunkMesh";
        trunk.RecalculateBounds();
        mf.sharedMesh = trunk;

        if (barkMaterial == null)
        {
            var shader = Shader.Find("Standard");
            barkMaterial = new Material(shader);

            if (cherryLogTexture != null)
            {
                barkMaterial.mainTexture = cherryLogTexture;
                barkMaterial.mainTextureScale = barkTiling;
            }
            else
            {
                barkMaterial.color = new Color(0.36f, 0.2f, 0.05f);
            }
        }

        mr.sharedMaterial = barkMaterial;

        //Nodes
        Vector3 trunkStartWorld = transform.TransformPoint(bottomNode);
        Vector3 trunkEndWorld = transform.TransformPoint(topNode);
        spawnedSegments.Add(new Segment { start = trunkStartWorld, end = trunkEndWorld, order = 1 });

        //Recursiviely create branches on trunk
        SpawnBranchesOnSegment(bottomNode, topNode, 1, mr.sharedMaterial, this.transform);

    }

    void SpawnBranchesOnSegment(Vector3 localStart, Vector3 localEnd, int parentOrder, Material commonMaterial, Transform frame)
    {
        if (parentOrder >= 3) return;

        Vector3 segStartWorld = frame.TransformPoint(localStart);
        Vector3 segEndWorld = frame.TransformPoint(localEnd);
        Vector3 parentDirWorld = (segEndWorld - segStartWorld).normalized;

        Vector3 upVector = Vector3.up;
        Vector3 rightVector = Vector3.Cross(parentDirWorld, upVector).normalized;
        if (rightVector.magnitude < 0.01f)
            rightVector = Vector3.Cross(parentDirWorld, Vector3.right).normalized;
        Vector3 fwdVector = Vector3.Cross(parentDirWorld, rightVector).normalized;

        float phiStart = Random.Range(0f, 2f * Mathf.PI);
        float goldenAngleRad = goldenAngleDeg * Mathf.Deg2Rad;

        float segmentLength = Vector3.Distance(segStartWorld, segEndWorld);

        float tStart = (parentOrder == 1)
            ? Mathf.Clamp01(order2StartHeight / Mathf.Max(segmentLength, 1e-6f))
            : 0.0f;

        float tEnd = 1f - endMargin;
        if (tStart >= tEnd) return;

        for (int s = 1; s <= branchSamples; s++)
        {
            float tBase = (s / (float)(branchSamples + 1));
            float t = Mathf.Lerp(tStart, tEnd, tBase);
            Vector3 basePosWorld = Vector3.Lerp(segStartWorld, segEndWorld, t);

            if (Random.value > branchChance) continue;

            //This create a more natural distribution of branches, it uses a aziumthal angle around the trunk
            float phi;
            if (usePhyllotaxis)
            {
                phi = phiStart + s * goldenAngleRad + Random.Range(-azimuth, azimuth) * Mathf.Deg2Rad;
            }
            else
            {
                phi = Random.Range(0f, 2f * Mathf.PI);
            }

            Vector3 radial = Mathf.Cos(phi) * rightVector + Mathf.Sin(phi) * fwdVector;

            int childOrder = parentOrder + 1;

            float angleDegree;
            float childRadius;
            float childLength;

            if (childOrder == 2)
            {
                // tilt in [25..45]
                angleDegree = Random.Range(minBranchAngle, maxBranchAngle);
                childRadius = branchRadius;
                childLength = Random.Range(branchMinLen, branchMaxLen);
            }
            else
            {
                // tilt in [−25..−45]
                angleDegree = -Random.Range(minBranchAngle, maxBranchAngle);
                childRadius = Random.Range(thirdMinRadius, thirdMaxRadius);
                childLength = Random.Range(thirdMinLen, thirdMaxLen);
            }

            Quaternion tilt = Quaternion.AngleAxis(angleDegree, radial);
            Vector3 childDirWorld = (tilt * parentDirWorld).normalized;

            if (childOrder == 3 && Vector3.Dot(childDirWorld, Vector3.down) < 0.1f)
                childDirWorld = Vector3.Slerp(childDirWorld, Vector3.down, 0.5f).normalized;

            var go = new GameObject(childOrder == 2 ? "Branch_O2" : "Branch_O3");
            go.transform.SetParent(frame, worldPositionStays: true);
            go.transform.position = basePosWorld;
            go.transform.rotation = Quaternion.FromToRotation(Vector3.up, childDirWorld);

            var bmf = go.AddComponent<MeshFilter>();
            var bmr = go.AddComponent<MeshRenderer>();
            bmr.sharedMaterial = barkMaterial;

            Mesh m = createTreeMesh(Vector3.zero, Vector3.up * childLength, childRadius);
            m.name = childOrder == 2 ? "BranchMesh_O2" : "BranchMesh_O3";
            m.RecalculateBounds();
            bmf.sharedMesh = m;

            if (childOrder == 2 || childOrder == 3)
            {
                Vector3 endWorld = basePosWorld + childDirWorld * childLength;

                var leaf = new GameObject(childOrder == 2 ? "Blossom_O2" : "Blossom_O3");
                leaf.transform.SetParent(go.transform, worldPositionStays: true);
                leaf.transform.position = endWorld;
                leaf.transform.rotation = Quaternion.FromToRotation(Vector3.up, childDirWorld);

                var lmf = leaf.AddComponent<MeshFilter>();
                var lmr = leaf.AddComponent<MeshRenderer>();

                //Either Pink cherry blossoms or simple green color
                var blossomMat = new Material(Shader.Find("Standard"));
                if (useCherryBlossoms)
                {
                    blossomMat.color = blossomColor; //Cherry Blossom Pink
                }
                else
                {
                    blossomMat.color = new Color(0.0f, 0.39f, 0.0f); //Dark Green
                }
                blossomMat.SetFloat("_Glossiness", 0.35f);
                lmr.sharedMaterial = blossomMat;

                lmf.sharedMesh = CreateBushOctahedron(0.18f, 0.5f, 1.8f);
            }

            //Nodes
            spawnedSegments.Add(new Segment
            {
                start = basePosWorld,
                end = basePosWorld + childDirWorld * childLength,
                order = childOrder
            });

            //recursively create branches
            if (childOrder < 3)
                SpawnBranchesOnSegment(Vector3.zero, Vector3.up * childLength, childOrder, commonMaterial, go.transform);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public Mesh createTreeMesh(Vector3 node1, Vector3 node2, float rad)
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[24 * 2 + 2];

        int[] triangles = new int[24 * 6 + 24 * 6];

        Vector3 direction = (node2 - node1).normalized;

        Vector3 up = Vector3.up;

        Vector3 right = Vector3.Cross(direction, up).normalized;
        if (right.magnitude < 0.01f)
            right = Vector3.Cross(direction, Vector3.right).normalized;

        Vector3 forward = Vector3.Cross(direction, right).normalized;

        
        for (int i = 0; i < 24; i++)
        {
            float angle = (i / 24f) * 2f * Mathf.PI;

            float x = Mathf.Cos(angle) * rad;
            float z = Mathf.Sin(angle) * rad;

            Vector3 rightOffset = right * x;
            Vector3 forwardOffset = forward * z;

            vertices[i] = node1 + rightOffset + forwardOffset; 
            vertices[i + 24] = node2 + rightOffset + forwardOffset;
        }

        vertices[48] = node1;
        vertices[49] = node2;

        Vector2[] uvs = new Vector2[vertices.Length];

        for (int i = 0; i < 24; i++)
        {
            float u = i / 24f;

            uvs[i] = new Vector2(u, 0f);
            uvs[i + 24] = new Vector2(u, 1f);
        }


        uvs[48] = new Vector2(0.5f, 0.5f);
        uvs[49] = new Vector2(0.5f, 0.5f);

        mesh.vertices = vertices;
        mesh.uv = uvs;

        
        for (int i = 0; i < 24; i++)
        {
            int next = (i + 1) % 24;
            triangles[i * 6 + 0] = i;
            triangles[i * 6 + 1] = next;
            triangles[i * 6 + 2] = i + 24;
            triangles[i * 6 + 3] = next;
            triangles[i * 6 + 4] = next + 24;
            triangles[i * 6 + 5] = i + 24;
        }

        for (int i = 0; i < 24; i++)
        {
            int next = (i + 1) % 24;
            int baseIndex = 24 * 6;
            triangles[baseIndex + i * 3 + 0] = i;
            triangles[baseIndex + i * 3 + 1] = next;
            triangles[baseIndex + i * 3 + 2] = 48;
        }

        for (int i = 0; i < 24; i++)
        {
            int next = (i + 1) % 24;
            int baseIndex = 24 * 6 + 24 * 3;
            triangles[baseIndex + i * 3 + 0] = 49;
            triangles[baseIndex + i * 3 + 1] = i + 24;
            triangles[baseIndex + i * 3 + 2] = next + 24;
        }

        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    }

    Mesh CreateBushOctahedron(float r = 0.18f, float flatness = 0.5f, float widen = 1.8f)
    {

        Mesh m = new Mesh();

        Vector3[] v = new Vector3[]
        {
        new Vector3( 0,  r * flatness, 0),  
        new Vector3( 0, -r * flatness, 0),  
        new Vector3( r * widen, 0, 0),
        new Vector3(-r * widen, 0, 0),
        new Vector3(0, 0,  r * widen),
        new Vector3(0, 0, -r * widen)
        };

        int[] t = new int[]
        {
        0, 2, 4,
        0, 4, 3,
        0, 3, 5,
        0, 5, 2,

        1, 4, 2,
        1, 3, 4,
        1, 5, 3,
        1, 2, 5
        };

        m.vertices = v;
        m.triangles = t;

        m.RecalculateNormals();
        return m;
    }
}
