
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
[ExecuteInEditMode]
public class MB_CubeSubdiv : MonoBehaviour
{
    public Material material;

    [Min(1)]
    public int subdiv = 2;

    private Mesh _mesh;
    private MeshFilter _meshFilter;
    private Vector3 size;

    void Awake() => Init();
    void OnValidate() => Init();

    void Init()
    {
        if (!gameObject) return;

        size = transform.localScale;

        _meshFilter = GetComponent<MeshFilter>();

        CalculateSubdivMesh();
    }

    void CalculateSubdivMesh()
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        float halfSize = 0.5f;

        // Génération des 6 faces
        GenerateFace(vertices, triangles, Vector3.forward, Vector3.right, Vector3.up);
        GenerateFace(vertices, triangles, Vector3.back, Vector3.left, Vector3.up);
        GenerateFace(vertices, triangles, Vector3.left, Vector3.forward, Vector3.up);
        GenerateFace(vertices, triangles, Vector3.right, Vector3.back, Vector3.up);
        GenerateFace(vertices, triangles, Vector3.up, Vector3.right, Vector3.back);
        GenerateFace(vertices, triangles, Vector3.down, Vector3.right, Vector3.forward);

        if (_mesh != null)
            DestroyImmediate(_mesh);

        _mesh = new Mesh
        {
            vertices = vertices.ToArray(),
            triangles = triangles.ToArray()
        };

        _mesh.RecalculateNormals();
        _mesh.RecalculateBounds();

        _meshFilter.sharedMesh = _mesh;

        GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    void GenerateFace(List<Vector3> vertices, List<int> triangles, Vector3 normal, Vector3 axisU, Vector3 axisV)
    {
        int startIndex = vertices.Count;

        for (int y = 0; y <= subdiv; y++)
        {
            for (int x = 0; x <= subdiv; x++)
            {
                float u = (float)x / subdiv - 0.5f;
                float v = (float)y / subdiv - 0.5f;

                Vector3 vertex = normal * 0.5f
                               + axisU * u
                               + axisV * v;

                vertices.Add(vertex);
            }
        }

        for (int y = 0; y < subdiv; y++)
        {
            for (int x = 0; x < subdiv; x++)
            {
                int i = startIndex + y * (subdiv + 1) + x;

                // Triangle 1
                triangles.Add(i);
                triangles.Add(i + 1);
                triangles.Add(i + subdiv + 1);

                // Triangle 2
                triangles.Add(i + 1);
                triangles.Add(i + subdiv + 2);
                triangles.Add(i + subdiv + 1);
            }
        }
    }
}
