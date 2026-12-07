using UnityEngine;

[RequireComponent(typeof(MeshRenderer),typeof(MeshFilter))]
[ExecuteInEditMode]
public class MB_Volume : MonoBehaviour
{
              public Material material;
    [Delayed] public int      subdiv = 1 ; 
    [Delayed] public float    sphereRadius = 1.5f ;

    private Mesh _mesh;
    private MeshFilter _meshFilter;

    void Awake()
    {
    
    }

    void CalculateSubdivMesh()
    {       
        Vector3[] vertices = GenerateVerts();
        int[] triangles = GenerateTries();

        int triangleCount = triangles.Length / 3;
       
        _mesh = new Mesh
        {
            name = "GeneratedMesh",
            vertices = vertices,
            subMeshCount = triangleCount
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

    private int[] GenerateTries()
    {
        throw new System.NotImplementedException();
    }

    private Vector3[] GenerateVerts()
    {
        throw new System.NotImplementedException();
    }
}
