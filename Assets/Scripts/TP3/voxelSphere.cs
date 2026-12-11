using System.Collections.Generic;
using UnityEngine;

public enum SphereCubeRelation
{
    Outside,
    Intersecting,
    Inside
}

[System.Serializable]
public class VoxelSphere : Cube
{
    [System.NonSerialized]
    public Vector3[]  sphereVertices;
    [System.NonSerialized]
    public int[]      sphereTriangles;
    public float      radius = .5f;
    [System.NonSerialized]
    public float boxSize = 2f; 
    public Vector3    center;
    [System.NonSerialized]
    public List<Cube> _cubes = new List<Cube>();
    public int        spheresubdiv;
    private Vector3   scatterCenter = Vector3.zero;

    public VoxelSphere(int subdiv, float radius, float min, float step) : base(subdiv)
    {
        this.radius = radius;
        spheresubdiv = subdiv;
        _cubes.Clear();
        var points = Create_Centered_Scatter_Point(min, step);
        foreach(var p in points)
            _cubes.Add(new Cube(1, p, step));
        
    }

    public VoxelSphere(int spheresubdiv, float radius, Vector3 center, float boxSize) : base(1)
    {
        this.spheresubdiv = Mathf.Clamp(spheresubdiv, 0, 8);
        this.radius = radius;
        this.center = center;
        this.boxSize = boxSize;
        UpdateMesh();
    }

    void GenerateSphere()
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        foreach (var cube in _cubes)
        {
            int offset = vertices.Count;

            vertices.AddRange(cube.GetVertices());

            foreach (int t in cube.GetTriangles())
                triangles.Add(t + offset);
        }

        sphereVertices = vertices.ToArray();
        sphereTriangles = triangles.ToArray();
    } 

    Vector3[] Create_Scatter_Point(float min, float step)
    {
        List<Vector3> _cloud = new List<Vector3>();
        Vector3 p;

        for (int i = 0; i <= spheresubdiv; i++)
            for (int j = 0; j <= spheresubdiv; j++)
                for (int k = 0; k <= spheresubdiv; k++)
                {
                    p =  scatterCenter + new Vector3(
                        min + i * step,
                        min + j * step,
                        min + k * step);
                    if(p.magnitude <= radius)
                        _cloud.Add(p);
                }
        return _cloud.ToArray();
    }

    Vector3[] Create_Centered_Scatter_Point(float min, float step)
    {
        List<Vector3> _cloud = new List<Vector3>();
        Vector3 p;

        for (int i = 0; i < spheresubdiv; i++)
            for (int j = 0; j < spheresubdiv; j++)
                for (int k = 0; k < spheresubdiv; k++)
                {
                    p = new Vector3(
                        min + (i + 0.5f) * step,
                        min + (j + 0.5f) * step,
                        min + (k + 0.5f) * step);
                    if ((p - center).magnitude <= radius)                    
                        _cloud.Add(p);
                    
                }
        return _cloud.ToArray();
    }

    public static SphereCubeRelation CheckSphereCube( Vector3 sphereCenter, float radius, Vector3 cubeCenter, float cubeSize)
    {
        Vector3 half = Vector3.one * (cubeSize / 2f);

        Vector3 closest = new Vector3(
            Mathf.Clamp(sphereCenter.x,
                cubeCenter.x - half.x, cubeCenter.x + half.x),
            Mathf.Clamp(sphereCenter.y,
                cubeCenter.y - half.y, cubeCenter.y + half.y),
            Mathf.Clamp(sphereCenter.z,
                cubeCenter.z - half.z, cubeCenter.z + half.z)
        );

        float distance = (sphereCenter - closest).sqrMagnitude;

        if (distance > radius * radius)
            return SphereCubeRelation.Outside;

        float maxDistance = 0f;

        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 corner = cubeCenter +
                        new Vector3(x, y, z) * (cubeSize / 2f);

                    maxDistance = Mathf.Max(
                        maxDistance,
                        (corner - sphereCenter).sqrMagnitude
                    );
                }

        if (maxDistance <= radius * radius)
            return SphereCubeRelation.Inside;

        return SphereCubeRelation.Intersecting;
    }


    public void GenerateOctree(Octree node, int depth, int maxDepth)
    {
        float half = boxSize / 2f;
        float h = node.size / 2f;
        if (node.center.x - h >= half  || node.center.x + h <= -half ||
            node.center.y - h >= half  || node.center.y + h <= -half ||
            node.center.z - h >= half  || node.center.z + h <= -half)
            return;

        SphereCubeRelation relation = CheckSphereCube(center, radius, node.center, node.size);

        if (relation == SphereCubeRelation.Outside)
            return;


        if (relation == SphereCubeRelation.Intersecting && depth < maxDepth)
        {
            node.Subdivide();

            foreach (var child in node.children)
                GenerateOctree(child, depth + 1, maxDepth);
            

            return;
        }

        _cubes.Add(new Cube(1, node.center, node.size));
    }


    public void UpdateMesh()
    {
        if (_cubes == null)
             _cubes = new List<Cube>();
        _cubes.Clear();

        Octree root = new Octree(Vector3.zero, boxSize);
        GenerateOctree(root, 0, Mathf.Clamp(spheresubdiv, 0, 8));
        GenerateSphere();
    }
}

