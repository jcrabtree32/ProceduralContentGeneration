using UnityEngine;

public class TireSpawner : MonoBehaviour
{
    public Transform[] wheelMounts;

    [Header("Tire Size")]
    public float rimRadius = 0.35f;

    public float tubeRadius = 0.10f;

    [Min(4)] public int curveSegmentsPerQuarter = 24;
    [Min(6)] public int radialSegments = 24; 

    public Material material;

    public bool randomize = false;
    public Vector2 rimRange = new Vector2(0.32f, 0.42f);
    public Vector2 tubeRange = new Vector2(0.09f, 0.12f);


    const float k = 0.552284749831f;

    void Start()
    {
        float R = rimRadius;
        float r = tubeRadius;

        if (randomize)
        {
            R = Random.Range(rimRange.x, rimRange.y);
            r = Random.Range(tubeRange.x, tubeRange.y);
        }

        foreach (var mount in wheelMounts)
        {
            if (mount == null) continue;
            SpawnTireAt(mount, R, r);
        }
    }

    void SpawnTireAt(Transform mount, float R, float r)
    {
        var root = new GameObject("Tire");
        root.transform.SetParent(mount, false);
        root.transform.localPosition = Vector3.zero;

        root.transform.localRotation = Quaternion.identity;
        var ls = mount.lossyScale;

        root.transform.localScale = new Vector3(
            ls.x != 0 ? 1f / ls.x : 1f,
            ls.y != 0 ? 1f / ls.y : 1f,
            ls.z != 0 ? 1f / ls.z : 1f
        );


        Vector3 C = Vector3.zero;
        Vector3 X = mount.right; 
        Vector3 Z = mount.forward;
        float h = k * R;

        Vector3 P0 = C + X * R;
        Vector3 P1 = C + Z * R;
        Vector3 P2 = C - X * R;
        Vector3 P3 = C - Z * R;

        MakeTubeQuarter(root.transform, "Quarter0",
            p0: P0,
            p1: P0 + Z * h,
            p2: P1 + X * h,
            p3: P1,
            r: r);

        MakeTubeQuarter(root.transform, "Quarter1",
            p0: P1,
            p1: P1 - X * h,
            p2: P2 + Z * h,
            p3: P2,
            r: r);

        MakeTubeQuarter(root.transform, "Quarter2",
            p0: P2,
            p1: P2 - Z * h,
            p2: P3 - X * h,
            p3: P3,
            r: r);

        MakeTubeQuarter(root.transform, "Quarter3",
            p0: P3,
            p1: P3 + X * h,
            p2: P0 - Z * h,
            p3: P0,
            r: r);

        root.transform.localRotation *= Quaternion.Euler(-90f, 0f, -30f);

    }

    void MakeTubeQuarter(Transform parent, string name, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float r)
    {
        var seg = new GameObject(name);
        seg.transform.SetParent(parent, false);

        var t0 = new GameObject("p0").transform;

        var t1 = new GameObject("p1").transform;

        var t2 = new GameObject("p2").transform;

        var t3 = new GameObject("p3").transform;

        t0.SetParent(seg.transform, false);
        t1.SetParent(seg.transform, false);
        t2.SetParent(seg.transform, false);
        t3.SetParent(seg.transform, false);

        t0.localPosition = p0;
        t1.localPosition = p1;
        t2.localPosition = p2;
        t3.localPosition = p3;

        // Add the BezierTube component that I made from BezierTube.cs
        seg.AddComponent<MeshFilter>();
        var mr = seg.AddComponent<MeshRenderer>();
        if (material) mr.sharedMaterial = material;

        var tube = seg.AddComponent<BezierTube>();
        tube.p0 = t0; tube.p1 = t1; tube.p2 = t2; tube.p3 = t3;
        tube.curveSegments = curveSegmentsPerQuarter;
        tube.radialSegments = radialSegments;
        tube.radius = r;


        tube.BuildNow();
    }
}
