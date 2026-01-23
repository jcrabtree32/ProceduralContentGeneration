using System.Collections.Generic;
using UnityEngine;

public class StreetMesh : MonoBehaviour
{

    public int texture_width = 512;
    public int texture_height = 512;
    public float scale = 0.5f;
    public int seed = 35623;
    public float roadWidth = 2f;
    public float roadLength = 6f;
    private int[,] grid;
    public enum RoadType
    {
        Straight,
        Turn,
        TJunction,
        Intersection,
        DeadEnd
    }

    // create a quad that is textured
    void Start()
    {
        Random.InitState(seed);

        int[,] grid = GenerateSubdivisionGrid(32, 32, 4, 0.9f, seed);
        AddIntersections(grid, 6);

        Buildings(grid, 6);
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (grid[row, col] == 1)
                {
                    var (type, rot) = FindRoadType(grid, col, row);
                    GameObject tile = MakeRoadTile(col, row, type);
                    tile.transform.rotation = Quaternion.Euler(0, rot, 0);
                }
            }
        }

    }

    private (RoadType, float) FindRoadType(int[,] grid, int x, int z)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);


        bool up = (z + 1 < rows) && grid[z + 1, x] == 1;
        bool down = (z - 1 >= 0) && grid[z - 1, x] == 1;
        bool left = (x - 1 >= 0) && grid[z, x - 1] == 1;
        bool right = (x + 1 < cols) && grid[z, x + 1] == 1;

        int count = (up ? 1 : 0) + (down ? 1 : 0) + (left ? 1 : 0) + (right ? 1 : 0);

        if (count == 1)
        {
            if (up) return (RoadType.DeadEnd, 180f);
            if (right) return (RoadType.DeadEnd, 270f);
            if (down) return (RoadType.DeadEnd, 0f);
            if (left) return (RoadType.DeadEnd, 90f);
        }


        if (count == 2)
        {
            if (up && down) return (RoadType.Straight, 0f);
            if (left && right) return (RoadType.Straight, 90f);

            if (down && left) return (RoadType.Turn, 0f);  
            if (left && up) return (RoadType.Turn, 90f);      
            if (up && right) return (RoadType.Turn, 180f);     
            if (right && down) return (RoadType.Turn, 270f); 
        }

        if (count == 3)
        {
            if (!up) return (RoadType.TJunction, 270f + 180f);
            if (!right) return (RoadType.TJunction, 0f + 180f);
            if (!down) return (RoadType.TJunction, 90f + 180f);
            if (!left) return (RoadType.TJunction, 180f + 180f);
        }

        if (count == 4)
        {
            return (RoadType.Intersection, 0f);
        }

        return (RoadType.Straight, 0f);
    }



    GameObject MakeRoadTile(int x, int z, RoadType streeComponent)
    {
        Mesh roadMesh = null;

        switch (streeComponent)
        {
            case RoadType.Straight:
                roadMesh = CreateRoadMesh(); break;
            case RoadType.Turn:
                roadMesh = CreateTurnMesh(); break;
            case RoadType.TJunction:
                roadMesh = CreateTJunctionMesh(); break;
            case RoadType.Intersection:
                roadMesh = CreateIntersectionMesh(); break;
            case RoadType.DeadEnd:
                roadMesh = CreateDeadEndMesh(); break;
        }


        GameObject segment = new GameObject($"Street_{x}_{z}");
        segment.AddComponent<MeshFilter>();
        segment.AddComponent<MeshRenderer>();

        segment.GetComponent<MeshFilter>().mesh = roadMesh;
        Renderer rend = segment.GetComponent<Renderer>();

        rend.material = new Material(Shader.Find("Standard"));

        rend.material.color = new Color(0.2f, 0.2f, 0.2f);

        rend.material.mainTexture = make_a_texture(0, 0);

        /*        // controlled offset: only shift every 6th row slightly
                if (z % 6 == 0)
                {
                    pos.x += roadWidth * 0.5f; // half-block shift
                }*/

        segment.transform.position = new Vector3(x * roadLength, 0, z * roadLength);
        return segment;
    }

    // create a mesh that consists of two triangles that makes up a quad
    Mesh CreateRoadMesh()
    {

        // create a mesh object
        Mesh mesh = new Mesh();

        // the vertices of a cube
        Vector3[] verts = new Vector3[4];

        // vertices for a rectangle centered at origin

        verts[0] = new Vector3(roadWidth / 2, 0, -roadLength / 2);
        verts[1] = new Vector3(roadWidth / 2, 0, roadLength / 2);

        verts[2] = new Vector3(-roadWidth / 2, 0, roadLength / 2);

        verts[3] = new Vector3(-roadWidth / 2, 0, -roadLength / 2);

        // create the uv coordinates

        Vector2[] uv = new Vector2[4];

        uv[0] = new Vector2(2, 0);
        uv[1] = new Vector2(2, 2);
        uv[2] = new Vector2(0, 2);

        uv[3] = new Vector2(0, 0);

        // two triangles for the face

        int[] tris = new int[6];  // need 3 vertices per triangle

        tris[0] = 0;
        tris[1] = 2;
        tris[2] = 1;
        tris[3] = 0;

        tris[4] = 3;
        tris[5] = 2;

        // save the vertices and triangles in the mesh object
        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.uv = uv;  // save the uv texture coordinates

        mesh.RecalculateNormals();  // automatically calculate the vertex normals

        return (mesh);
    }

    private Mesh CreateDeadEndMesh()
    {
        Mesh mesh = new Mesh();

        float width = roadWidth / 2f;
        float length = roadLength / 2f;

        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        List<Vector2> uv = new List<Vector2>();

        Vector3 offset = new Vector3(0, 0, -length / 2f);

        verts.Add(new Vector3(-width, 0, -length) - offset);
        verts.Add(new Vector3(width, 0, -length) - offset);
        verts.Add(new Vector3(width, 0, length) - offset);
        verts.Add(new Vector3(-width, 0, length) - offset);
        verts.Add(new Vector3(-width, 0, length));
        verts.Add(new Vector3(width, 0, length));
        verts.Add(new Vector3(0, 0, length - width));

        tris.Add(0);
        tris.Add(2);
        tris.Add(1);
        tris.Add(0);
        tris.Add(3);
        tris.Add(2);

        tris.Add(4);
        tris.Add(6);
        tris.Add(5);

        for (int i = 0; i < verts.Count; i++)
        {
            float z = verts[i].z;
            float x = verts[i].x;
            uv.Add(new Vector2(x / roadLength * 2f, z / roadLength * 2f));
        }

        mesh.vertices = verts.ToArray();

        mesh.triangles = tris.ToArray();
        mesh.uv = uv.ToArray();

        mesh.RecalculateNormals();
        return mesh;

    }

    private Mesh CreateIntersectionMesh()
    {
        Mesh mesh = new Mesh();

        float width = roadWidth / 2f;
        float length = roadLength / 2f;


        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        List<Vector2> uv = new List<Vector2>();

        verts.Add(new Vector3(-width, 0, -length));
        verts.Add(new Vector3(width, 0, -length));
        verts.Add(new Vector3(width, 0, length));
        verts.Add(new Vector3(-width, 0, length));

        verts.Add(new Vector3(-length, 0, -width));
        verts.Add(new Vector3(length, 0, -width));
        verts.Add(new Vector3(length, 0, width));
        verts.Add(new Vector3(-length, 0, width));

        tris.Add(0);
        tris.Add(2);
        tris.Add(1);
        tris.Add(0);
        tris.Add(3);
        tris.Add(2);

        tris.Add(4);
        tris.Add(6);
        tris.Add(5);
        tris.Add(4);
        tris.Add(7);
        tris.Add(6);

        for (int i = 0; i < verts.Count; i++)
        {
            float z = verts[i].z;
            float x = verts[i].x;
            uv.Add(new Vector2(x / roadLength * 2f, z / roadLength * 2f));
        }

        mesh.vertices = verts.ToArray();
        mesh.triangles = tris.ToArray();
        mesh.uv = uv.ToArray();

        mesh.RecalculateNormals();

        return mesh;
    }

    private Mesh CreateTJunctionMesh()
    {
        Mesh mesh = new Mesh();

        float width = roadWidth / 2f;
        float length = roadLength / 2f;


        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        List<Vector2> uv = new List<Vector2>();

        verts.Add(new Vector3(-width, 0, -length));
        verts.Add(new Vector3(width, 0, -length));
        verts.Add(new Vector3(width, 0, length));
        verts.Add(new Vector3(-width, 0, length));

        /*        float stubLength = roadLength;

                verts.Add(new Vector3(0f, 0, -width));
                verts.Add(new Vector3(stubLength, 0, -width));
                verts.Add(new Vector3(stubLength, 0, width));
                verts.Add(new Vector3(0f, 0, width));*/
        /*
                verts.Add(new Vector3(0f, 0, -width));
                verts.Add(new Vector3(length, 0, -width));
                verts.Add(new Vector3(length, 0, width));
                verts.Add(new Vector3(0f, 0, width));*/

        /*        float stubLength = roadLength;

                verts.Add(new Vector3(0f, 0, -width));
                verts.Add(new Vector3(stubLength, 0, -width));
                verts.Add(new Vector3(stubLength, 0, width));
                verts.Add(new Vector3(0f, 0, width));*/

        /*        float stubLength = length; // could extend more if needed
                verts.Add(new Vector3(-width, 0, -width));
                verts.Add(new Vector3(stubLength, 0, -width));
                verts.Add(new Vector3(stubLength, 0, width));
                verts.Add(new Vector3(-width, 0, width));
        */

        float stubLength = roadLength / 2f; // extend half-block out
        verts.Add(new Vector3(-width, 0, -width));
        verts.Add(new Vector3(stubLength, 0, -width));
        verts.Add(new Vector3(stubLength, 0, width));
        verts.Add(new Vector3(-width, 0, width));
        tris.Add(0);
        tris.Add(2);
        tris.Add(1);
        tris.Add(0);
        tris.Add(3);
        tris.Add(2);

        tris.Add(4);
        tris.Add(6);
        tris.Add(5);
        tris.Add(4);
        tris.Add(7);
        tris.Add(6);

        for (int i = 0; i < verts.Count; i++)
        {
            float z = verts[i].z;
            float x = verts[i].x;
            uv.Add(new Vector2(x / roadLength * 2f, z / roadLength * 2f));
        }

        mesh.vertices = verts.ToArray();
        mesh.triangles = tris.ToArray();
        mesh.uv = uv.ToArray();

        mesh.RecalculateNormals();

        return mesh;

    }

    Mesh CreateTurnMesh()
    {
        Mesh mesh = new Mesh();

        int segments = 16;
        float innerRadius = roadLength - roadWidth;


        float outerRadius = roadLength;

        List<Vector3> verts = new List<Vector3>();

        List<int> tris = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        Vector3 offset = new Vector3(-roadLength / 1.25f, 0, -roadLength / 1.25f);

        for (int i = 0; i <= segments; i++)
        {
            float angle = Mathf.PI / 2f * (i / (float)segments);
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            Vector3 outer = new Vector3(cos * outerRadius, 0, sin * outerRadius) + offset;
            verts.Add(outer);
            uvs.Add(new Vector2(outer.x / roadLength * 2f, outer.z / roadLength * 2f));

            Vector3 inner = new Vector3(cos * innerRadius, 0, sin * innerRadius) + offset;
            verts.Add(inner);
            uvs.Add(new Vector2(inner.x / roadLength * 2f, inner.z / roadLength * 2f));
            /*            verts.Add(new Vector3(cos * outerRadius, 0, sin * outerRadius));
                        uvs.Add(new Vector2(cos, sin));

                        verts.Add(new Vector3(cos * innerRadius, 0, sin * innerRadius));
                        uvs.Add(new Vector2(cos, sin));*/
        }

        for (int i = 0; i < segments; i++)
        {
            int i0 = i * 2;
            int i1 = i0 + 1;
            int i2 = i0 + 2;
            int i3 = i0 + 3;

            tris.Add(i0);
            tris.Add(i1);
            tris.Add(i2);
            tris.Add(i2);
            tris.Add(i1);
            tris.Add(i3);
        }

        mesh.vertices = verts.ToArray();

        mesh.triangles = tris.ToArray();
        mesh.uv = uvs.ToArray();

        mesh.RecalculateNormals();
        return mesh;
    }

    // create a texture with Perlin noise
    Texture2D make_a_texture(float xoffset, float yoffset)
    {

        Texture2D texture = new Texture2D(texture_width, texture_height);
        Color[] colors = new Color[texture_width * texture_height];

        // Create perlin noise pattern
        for (int i = 0; i < texture_width; i++)
            for (int j = 0; j < texture_height; j++)
            {
                float x = scale * (i / (float)texture_width + xoffset);
                float y = scale * (j / (float)texture_height) + yoffset;
                float t = Mathf.PerlinNoise(x, y);                          
                colors[j * texture_width + i] = new Color(t, t, t, 1.0f); 
            }

        texture.SetPixels(colors);

        texture.Apply();

        return (texture);
    }

    int[,] GenerateSubdivisionGrid(int rows, int cols, int maxDepth, float splitChance, int seed)
    {
        System.Random random = new System.Random(seed);
        int[,] grid = new int[rows, cols];

        // This creates a border around the streets , with curves
        for (int x = 0; x < cols; x++) { grid[0, x] = 1; grid[rows - 1, x] = 1; }
        for (int z = 0; z < rows; z++) { grid[z, 0] = 1; grid[z, cols - 1] = 1; }

        // Recursive subdivision
        void Subdivide(int minX, int maxX, int minZ, int maxZ, int depth)
        {
            if (depth >= maxDepth) return;
            if (random.NextDouble() > splitChance) return;

            bool split = random.Next(2) == 0;

            if (split && maxX - minX > 4) // need enough width
            {
                int splitX = random.Next(minX + 2, maxX - 2);

                // Draw vertical road line
                for (int z = minZ; z <= maxZ; z++)
                    grid[z, splitX] = 1;

                // Recurse into left/right halves
                Subdivide(minX, splitX, minZ, maxZ, depth + 1);
                Subdivide(splitX, maxX, minZ, maxZ, depth + 1);
            }
            else if (!split && maxZ - minZ > 4) // need enough height
            {
                int splitZ = random.Next(minZ + 2, maxZ - 2);

                // Draw horizontal road line
                for (int x = minX; x <= maxX; x++)
                    grid[splitZ, x] = 1;

                // Recurse into top/bottom halves
                Subdivide(minX, maxX, minZ, splitZ, depth + 1);
                Subdivide(minX, maxX, splitZ, maxZ, depth + 1);
            }
        }

        Subdivide(0, cols-1, 0, rows-1, 0);

        return grid;
    }

    private void AddIntersections(int[,] grid, int runLength = 6)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        // Scan rows
        for (int r = 0; r < rows; r++)
        {
            int start = -1;
            for (int c = 0; c <= cols; c++)
            {
                if (c < cols && grid[r, c] == 1)
                {
                    if (start == -1) start = c;
                }
                else if (start != -1)
                {
                    int length = c - start;
                    if (length > runLength)
                    {
                        int mid = start + length / 2;
                        for (int rr = 0; rr < rows; rr++)
                            grid[rr, mid] = 1;
                    }
                    start = -1;
                }
            }
        }

        for (int c = 0; c < cols; c++)
        {
            int start = -1;
            for (int r = 0; r <= rows; r++)
            {
                if (r < rows && grid[r, c] == 1)
                {
                    if (start == -1) start = r;
                }
                else if (start != -1)
                {
                    int length = r - start;
                    if (length > runLength)
                    {
                        int mid = start + length / 2;
                        for (int cc = 0; cc < cols; cc++)
                            grid[mid, cc] = 1;
                    }
                    start = -1;
                }
            }
        }
    }
    void Buildings(int[,] grid, int min = 6)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        List<Vector2Int> candidates = new List<Vector2Int>();

        //get the empty patches
        for (int r = 1; r < rows - 1; r++)
        {
            for (int c = 1; c < cols - 1; c++)
            {
                bool empty = true;

                for (int downr = -1; downr <= 1; downr++)
                {
                    for (int downc = -1; downc <= 1; downc++)
                    {
                        if (grid[r + downr, c + downc] != 0)
                        {
                            empty = false;
                            break;
                        }
                    }
                    if (!empty) break;
                }

                if (empty)
                {
                    candidates.Add(new Vector2Int(c, r));
                }
            }
        }

        // shuffle them
        for (int i = 0; i < candidates.Count; i++)
        {
            int j = Random.Range(i, candidates.Count);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        int spawns = Mathf.Min(Mathf.Max(min, candidates.Count), candidates.Count);

        for (int i = 0; i < spawns; i++)
        {
            var center = candidates[i];
            Vector3 pos = new Vector3(center.x * roadLength, 0, center.y * roadLength);

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

            cube.transform.position = pos + new Vector3(0, 1f, 0);

            cube.transform.localScale = new Vector3(roadLength * 2f, Random.Range(2f, 6f), roadLength * 2f);
            cube.name = $"Building_{center.x}_{center.y}";
        }
    }




    // update is called once per frame
    void Update()
    {

    }

}
