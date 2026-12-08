using System.Collections.Generic;
using UnityEngine;
using CubeSubdiv;
using System.Linq;

[RequireComponent(typeof(MeshRenderer),typeof(MeshFilter))]
[ExecuteInEditMode]
public class MB_Volume : MonoBehaviour
{
    [Header("Sphere")]
              public Material material;
    [Delayed] public float    sphereRadius = 1.5f ;
    [Header("Box parameters")]
    [Delayed] public int      subdiv = 1 ; 
    [Delayed] public Vector3  spaceDimension = new Vector3(2f,2f,2f);

    private Mesh _mesh;
    private MeshFilter _meshFilter;
    private Vector3[] _scatter_Point;
    private List<Cube> _cubes;
    private List<VoxelSphere> _spheres;


    struct VoxelSphere
    {
        public Vector3[] vertices;
        public int[]     triangles;
        public float     radius;
        public Vector3  center;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(Vector3.zero, spaceDimension);
    }

    void OnValidate()
    {
        _cubes = new List<Cube>();
        _spheres = new List<VoxelSphere>();

        Vector3 min = -spaceDimension / 2f;
        Vector3 step = spaceDimension / subdiv;

        _scatter_Point = Create_Centered_Scatter_Point(min, step);
        foreach(var p in _scatter_Point)
        {
            _cubes.Add(new Cube(
                1,
                p,
                step.x
            ));
        }      

        CreateSphere();
    }

    Vector3[] Create_Scatter_Point(Vector3 min, Vector3 step)
    {
        List<Vector3> _cloud = new List<Vector3>();
        Vector3 p;

        for (int i = 0; i <= subdiv; i++)
            for (int j = 0; j <= subdiv; j++)
                for (int k = 0; k <= subdiv; k++)
                {
                    p = new Vector3(
                        min.x + i * step.x,
                        min.y + j * step.y,
                        min.z + k * step.z);
                    if(p.magnitude <= sphereRadius)
                        _cloud.Add(p);
                }
        return _cloud.ToArray();
    }

    Vector3[] Create_Centered_Scatter_Point(Vector3 min, Vector3 step)
    {
        List<Vector3> _cloud = new List<Vector3>();
        Vector3 p;

        for (int i = 0; i < subdiv; i++)
            for (int j = 0; j < subdiv; j++)
                for (int k = 0; k < subdiv; k++)
                {
                    p = new Vector3(
                        min.x + (i + 0.5f) * step.x,
                        min.y + (j + 0.5f) * step.y,
                        min.z + (k + 0.5f) * step.z);
                    if(p.magnitude <= sphereRadius)
                        _cloud.Add(p);
                }
        return _cloud.ToArray();
    }

    void CreateSphere()
    {       
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        
       foreach (var cube in _cubes)
        {
            int offset = vertices.Count;          
            vertices.AddRange(cube.vertices);
            foreach (int t in cube.triangles)
                triangles.Add(t + offset);       
        }

        _mesh = new Mesh
        {
            name = "GeneratedMesh",
            vertices = vertices.ToArray(),
            triangles = triangles.ToArray()
        };

        _mesh.RecalculateNormals();
        _mesh.RecalculateBounds();
        
        _meshFilter = gameObject.GetComponent<MeshFilter>();

        if (_meshFilter == null)
            _meshFilter = gameObject.AddComponent<MeshFilter>();
        _meshFilter.sharedMesh = _mesh;

        // Un matériau par sous-mesh
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
       
        meshRenderer.sharedMaterial = material;
    }   
}
