using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEditor;
using UnityEngine.Rendering.Universal.Internal;

[RequireComponent(typeof(MeshRenderer),typeof(MeshFilter))]
[ExecuteInEditMode]
public class MB_Volume : MonoBehaviour
{
    [Header("Box parameters")]
    [Delayed] public int   subdiv = 1 ; 
    [Delayed] public float spaceDimension = 2f;
    
    [Header("Sphere")]
    public Material material;
    public Vector3  center;
    [Delayed] public float radius = .5f;
    [Delayed, Range(0, 8)] public int sphereSubdiv = 4;  
    public List<VoxelSphere> spheres = new List<VoxelSphere>();

    private Mesh _mesh;
    private MeshFilter _meshFilter;


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(spaceDimension, spaceDimension, spaceDimension));
    }

    void OnValidate()
    { 
        RebuildMesh();
    }

    void RebuildMesh()
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        foreach (var sphere in spheres)
        {
            sphere.boxSize = spaceDimension;
            sphere.UpdateMesh();
            int offset = vertices.Count;

            vertices.AddRange(sphere.sphereVertices);

            foreach (int t in sphere.sphereTriangles)
                triangles.Add(t + offset);
        }

        if (_mesh != null)
            DestroyImmediate(_mesh);

        _mesh = new Mesh
        {
            name = "GeneratedMesh",
            indexFormat = UnityEngine.Rendering.IndexFormat.UInt32,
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


    public void AddVoxelSphere()
    {
        spheres.Add(new VoxelSphere(sphereSubdiv, radius, center,spaceDimension));
        RebuildMesh();
    }
    
    public void RemoveLastVoxelSphere()
    {
        if(spheres.Count() > 0)
            spheres.Remove(spheres.Last());
        RebuildMesh();
    }
}

[CustomEditor(typeof(MB_Volume))]
public class MB_VolumeEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.BeginHorizontal();
        MB_Volume volume = (MB_Volume)target;

        if (GUILayout.Button("Add voxel sphere"))
            volume.AddVoxelSphere();
        if (GUILayout.Button("Remove last voxel sphere"))
            volume.RemoveLastVoxelSphere();
        EditorGUILayout.EndHorizontal();
    }
}
