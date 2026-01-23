using UnityEngine;

[SelectionBase]
public class AntennaManager : MonoBehaviour
{
    public enum AntennaType { Straight, Arced, Squiggly }

    public Transform mount;
    public Material tubeMaterial;
    public Material sphereMaterial;

    public AntennaType startType = AntennaType.Straight;
    public bool randomizeTypeOnSpawn = true;

    [Header("Length of Antenna")]
    public float minHeight = 0.9f;
    public float maxHeight = 1.6f;

    [Min(2)] public int curveSegments = 32;
    [Min(3)] public int radialSegments = 16;
    [Min(0.0001f)] public float radius = 0.03f;
    public bool addEndCaps = true;

    [Header("Shapes")]
    public float arcSideOffset = 0.25f;
    public float squiggleAmplitude = 0.20f;
    public int squiggleSegments = 3;

    [Header("Sphere on Top")]
    public float sphereRadius = 0.04f;

    [Header("Random Color")]
    public bool randomizeColorOnSpawn = true;

    public Color minColor = new Color(0.15f, 0.15f, 0.15f, 1f);
    public Color maxColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    GameObject _current;
    Color _currentTint;

    void Start()
    {
        if (!mount) mount = transform;
        AntennaType type = (AntennaType)Random.Range(0, 3);
        Build(type);
    }

    void Update() 
    {
    }

    public void Build(AntennaType type)
    {
        ClearCurrent();

        _current = new GameObject($"Antenna_{type}");

        _current.transform.SetParent(mount, false);
        _current.transform.localPosition = Vector3.zero;

        _current.transform.localRotation = Quaternion.identity;
        var ls = mount.lossyScale;
        _current.transform.localScale = new Vector3(

            ls.x != 0 ? 1f / ls.x : 1f,
            ls.y != 0 ? 1f / ls.y : 1f,
            ls.z != 0 ? 1f / ls.z : 1f
        );

        if (randomizeColorOnSpawn)
        {
            _currentTint = new Color(
                Random.Range(minColor.r, maxColor.r),
                Random.Range(minColor.g, maxColor.g),

                Random.Range(minColor.b, maxColor.b),
                Random.Range(minColor.a, maxColor.a)
            );
        }
        else
        {
            _currentTint = Color.white;
        }

        float H = Mathf.Clamp(Random.Range(minHeight, maxHeight), 0.01f, 999f);

        switch (type)
        {
            case AntennaType.Straight: BuildStraight(_current.transform, H); break;
            case AntennaType.Arced: BuildArced(_current.transform, H); break;
            case AntennaType.Squiggly: BuildSquiggly(_current.transform, H); break;
        }
    }

    void ClearCurrent()
    {
        if (_current == null) return;
#if UNITY_EDITOR
        if (Application.isPlaying) Destroy(_current);
        else DestroyImmediate(_current);
#else
        Destroy(_current);
#endif
        _current = null;
    }


    void BuildStraight(Transform parent, float H)
    {
        Vector3 p0 = Vector3.zero, p3 = new Vector3(0, H, 0);

        Vector3 p1 = Vector3.Lerp(p0, p3, 1f / 3f);
        Vector3 p2 = Vector3.Lerp(p0, p3, 2f / 3f);

        var tube = MakeTubeGO("StraightTube", parent, p0, p1, p2, p3);
        AddTipSphere(tube.p3);
    }

    void BuildArced(Transform parent, float H)
    {
        Vector3 p0 = Vector3.zero, p3 = new Vector3(0, H, 0);

        Vector3 s = new Vector3(arcSideOffset, 0, 0);

        Vector3 p1 = Vector3.Lerp(p0, p3, 0.33f) + s * 0.8f;

        Vector3 p2 = Vector3.Lerp(p0, p3, 0.66f) + s * 0.8f;

        var tube = MakeTubeGO("ArcedTube", parent, p0, p1, p2, p3);
        AddTipSphere(tube.p3);
    }

    void BuildSquiggly(Transform parent, float H)
    {
        int segs = Mathf.Max(1, squiggleSegments);
        float segH = H / segs;
        float dir = 1f;

        GameObject group = new GameObject("SquigglyGroup");
        group.transform.SetParent(parent, false);

        Transform lastP3 = null;

        for (int i = 0; i < segs; i++)
        {
            var root = new GameObject($"SquigSeg_{i}");
            root.transform.SetParent(group.transform, false);

            Transform p0T, p1T, p2T, p3T;
            CreateControlPointSet(root.transform, out p0T, out p1T, out p2T, out p3T);

            if (i == 0)
                p0T.localPosition = Vector3.zero;
            else
            {
                Vector3 prevEndLocal = group.transform.InverseTransformPoint(lastP3.position);

                root.transform.localPosition = prevEndLocal;
                p0T.localPosition = Vector3.zero;
            }

            Vector3 p3 = new Vector3(0, segH, 0);
            Vector3 sway = new Vector3(dir * squiggleAmplitude, 0, 0);
            Vector3 p1 = new Vector3(0, segH * 0.33f, 0) + sway;
            Vector3 p2 = new Vector3(0, segH * 0.66f, 0) - sway;

            p1T.localPosition = p1;
            p2T.localPosition = p2;
            p3T.localPosition = p3;

            AddTubeComponent(root, p0T, p1T, p2T, p3T).BuildNow();
            lastP3 = p3T;
            dir *= -1f;
        }

        if (lastP3) AddTipSphere(lastP3);
    }


    (BezierTube tube, Transform p0, Transform p1, Transform p2, Transform p3)
        MakeTubeGO(string name, Transform parent, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent, false);

        Transform t0, t1, t2, t3;
        CreateControlPointSet(root.transform, out t0, out t1, out t2, out t3);
        t0.localPosition = p0; t1.localPosition = p1; t2.localPosition = p2; t3.localPosition = p3;

        var tube = AddTubeComponent(root, t0, t1, t2, t3);
        tube.BuildNow();
        return (tube, t0, t1, t2, t3);
    }

    void CreateControlPointSet(Transform parent, out Transform p0, out Transform p1, out Transform p2, out Transform p3)
    {
        p0 = new GameObject("p0").transform;
        p1 = new GameObject("p1").transform;
        p2 = new GameObject("p2").transform;
        p3 = new GameObject("p3").transform;
        p0.SetParent(parent, false); p1.SetParent(parent, false);
        p2.SetParent(parent, false); p3.SetParent(parent, false);
    }

    BezierTube AddTubeComponent(GameObject root, Transform p0, Transform p1, Transform p2, Transform p3)
    {
        root.AddComponent<MeshFilter>();
        var mr = root.AddComponent<MeshRenderer>();
        if (tubeMaterial)
        {
            mr.sharedMaterial = tubeMaterial;

            if (randomizeColorOnSpawn)
            {
                mr.material = new Material(tubeMaterial);
                mr.material.color = _currentTint;
            }
        }

        var tube = root.AddComponent<BezierTube>();
        tube.p0 = p0; tube.p1 = p1; tube.p2 = p2; tube.p3 = p3;

        tube.curveSegments = curveSegments;
        tube.radialSegments = radialSegments;
        tube.radius = radius;

        var f = typeof(BezierTube).GetField("addEndCaps");
        if (f != null) f.SetValue(tube, addEndCaps);

        return tube;
    }

    void AddTipSphere(Transform tip)
    {
        var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = "AntennaTip";

        sphere.transform.SetParent(tip, false);
        sphere.transform.localPosition = Vector3.zero;
        sphere.transform.localRotation = Quaternion.identity;

        sphere.transform.localScale = Vector3.one * (sphereRadius * 2f);

        if (sphereMaterial)
        {
            var smr = sphere.GetComponent<MeshRenderer>();
            smr.sharedMaterial = sphereMaterial;

            if (randomizeColorOnSpawn)
            {
                smr.material = new Material(sphereMaterial);

                smr.material.color = _currentTint;
            }
        }

        var col = sphere.GetComponent<Collider>();
        if (col) Destroy(col);
    }
}
