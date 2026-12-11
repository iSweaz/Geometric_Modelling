using System;
using System.Collections.Generic;
using Unity.VisualScripting;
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

    public void ClearMesh()
    {
        _cubes?.Clear();
        sphereVertices = new Vector3[0];
        sphereTriangles = new int[0];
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

    SphereCubeRelation CheckUnion(List<VoxelSphere> spheres, Vector3 cubeCenter, float cubeSize)
    {
        bool anyIntersecting = false;

        foreach (var s in spheres)
        {
            var r = CheckSphereCube(s.center, s.radius, cubeCenter, cubeSize);

            if (r == SphereCubeRelation.Inside)
                return SphereCubeRelation.Inside;

            if (r == SphereCubeRelation.Intersecting)
                anyIntersecting = true;
        }

        return anyIntersecting ? SphereCubeRelation.Intersecting : SphereCubeRelation.Outside;
    }


    private SphereCubeRelation CheckInstersction(List<VoxelSphere> spheres, Vector3 cubeCenter, float cubeSize)
    {

        bool allInside = true;

        foreach (var s in spheres)
        {
            var r = CheckSphereCube(s.center, s.radius, cubeCenter, cubeSize);

            if (r == SphereCubeRelation.Outside)
                return SphereCubeRelation.Outside;   

            if (r == SphereCubeRelation.Intersecting)
                allInside = false;
        }

        return allInside ? SphereCubeRelation.Inside : SphereCubeRelation.Intersecting;
    }


    public void GenerateOctree(Octree node, int depth, int maxDepth, OperatorMode mode, List<VoxelSphere> spheres)
    {
        float half = boxSize / 2f;
        float h = node.size / 2f;
        if (node.center.x - h >= half  || node.center.x + h <= -half ||
            node.center.y - h >= half  || node.center.y + h <= -half ||
            node.center.z - h >= half  || node.center.z + h <= -half)
            return;

        SphereCubeRelation relation;
        switch (mode) 
        {
            case OperatorMode.Union :
                relation = CheckUnion(spheres, node.center, node.size);
                break;
            case OperatorMode.Intersect :
                relation = CheckInstersction(spheres, node.center, node.size);
                break;
            default : 
                 relation = CheckSphereCube(center, radius, node.center, node.size);
                 break;            
        }
        
        if (relation == SphereCubeRelation.Outside)
            return;


        if (relation == SphereCubeRelation.Intersecting && depth < maxDepth)
        {
            node.Subdivide();

            foreach (var child in node.children)
                GenerateOctree(child, depth + 1, maxDepth, mode, spheres);

            return;
        }

        _cubes.Add(new Cube(1, node.center, node.size));
    }



    public void UpdateMesh(OperatorMode mode, List<VoxelSphere> spheres)
    {
        Debug.Log($"{spheres.IndexOf(this)}: {spheres.Count} autres sphères, centre={center}, subdiv={spheresubdiv}");
        if (_cubes == null)
             _cubes = new List<Cube>();
        _cubes.Clear();

        Octree root = new Octree(Vector3.zero, boxSize);
        GenerateOctree(root, 0, Mathf.Clamp(spheresubdiv, 0, 8),mode, spheres);
        GenerateSphere();
    }
}

