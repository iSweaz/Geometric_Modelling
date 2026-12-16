using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;
using UnityEngine.UIElements;


[System.Serializable]
public class Cube 
{
    private Mesh mesh;
    private List<Vector3> vertices;
    private List<int> triangles;
    private List<Face> faces;
    private int subdiv = 1;

    private Vector3 _center;
    public Vector3 cubeCenter
    {
        get => _center;
        set => _center = value;
    }

    private float _size;
    public float cubeSize
    {
        get => _size;
        set => _size = value;
    }

    private int _visibility;
    public int cubeVisibility
    {
        get => _visibility;
        set => _visibility = value;        
    }
    
    public List<Vector3> GetVertices()  => vertices;
    public List<int>     GetTriangles() => triangles;

    public class Face
    {
        public List<Vector3> vertices;
        public List<int> triangles;
        public Face(List<Vector3> vertices, List<int> triangles)
        {
            this.vertices = vertices;
            this.triangles = triangles;
        }
    }

    public Cube(int subdiv)
    {
        this.subdiv = subdiv;
        faces = new List<Face>();
        vertices = new List<Vector3>();
        triangles = new List<int>();
        mesh = GenerateCube(ref vertices, ref triangles, ref faces, this.subdiv);
    }

    public Cube(int subdiv, Vector3 center, float size, int visibility = 100)
    {
        this.subdiv = subdiv;
        cubeCenter = center;
        cubeSize = size;
        cubeVisibility = visibility;
        faces = new List<Face>();
        vertices = new List<Vector3>();
        triangles = new List<int>();
        mesh = GenerateCube(ref vertices, ref triangles, ref faces, subdiv, cubeCenter, cubeSize);
    }

    static Mesh GenerateCube(ref List<Vector3> vertices, ref List<int> triangles, ref List<Face> faces, int subdiv)
    {
        faces.Add(GenerateFace(subdiv, Vector3.forward, Vector3.right,   Vector3.up));
        faces.Add(GenerateFace(subdiv, Vector3.back,    Vector3.left,    Vector3.up));
        faces.Add(GenerateFace(subdiv, Vector3.left,    Vector3.forward, Vector3.up));
        faces.Add(GenerateFace(subdiv, Vector3.right,   Vector3.back,    Vector3.up));
        faces.Add(GenerateFace(subdiv, Vector3.up,      Vector3.right,   Vector3.back));
        faces.Add(GenerateFace(subdiv, Vector3.down,    Vector3.right,   Vector3.forward));

        foreach (Face face in faces)
        {
            int offset = vertices.Count;
            vertices.AddRange(face.vertices);
            foreach (int t in face.triangles)
                triangles.Add(t + offset);
        }

        Mesh _mesh = new Mesh
        {
            vertices = vertices.ToArray(),
            triangles = triangles.ToArray()
        };

        _mesh.RecalculateNormals();
        _mesh.RecalculateBounds();

        return _mesh;
    }

    
    
    static Mesh GenerateCube(ref List<Vector3> vertices, ref List<int> triangles, ref List<Face> faces,
                        int subdiv, Vector3 center, float size)
    {
        faces.Add(GenerateFace(subdiv, Vector3.forward, Vector3.right,   Vector3.up,      center, size));
        faces.Add(GenerateFace(subdiv, Vector3.back,    Vector3.left,    Vector3.up,      center, size));
        faces.Add(GenerateFace(subdiv, Vector3.left,    Vector3.forward, Vector3.up,      center, size));
        faces.Add(GenerateFace(subdiv, Vector3.right,   Vector3.back,    Vector3.up,      center, size));
        faces.Add(GenerateFace(subdiv, Vector3.up,      Vector3.right,   Vector3.back,    center, size));
        faces.Add(GenerateFace(subdiv, Vector3.down,    Vector3.right,   Vector3.forward, center, size));

        foreach (Face face in faces)
        {
            int offset = vertices.Count;
            vertices.AddRange(face.vertices);
            foreach (int t in face.triangles)
                triangles.Add(t + offset);
        }

        Mesh _mesh = new Mesh
        {
            indexFormat = UnityEngine.Rendering.IndexFormat.UInt32,
            vertices = vertices.ToArray(),
            triangles = triangles.ToArray()
        };

        _mesh.RecalculateNormals();
        _mesh.RecalculateBounds();
        return _mesh;
    }

    
    static protected Face GenerateFace(int subdiv, Vector3 normal, Vector3 axisU, Vector3 axisV)
{
    var faceVertices  = new List<Vector3>();
    var faceTriangles = new List<int>();

    for (int y = 0; y <= subdiv; y++)
    {
        for (int x = 0; x <= subdiv; x++)
        {
            float u = (float)x / subdiv - 0.5f;
            float v = (float)y / subdiv - 0.5f;

            faceVertices.Add(normal * 0.5f + axisU * u + axisV * v);
        }
    }

    for (int y = 0; y < subdiv; y++)
    {
        for (int x = 0; x < subdiv; x++)
        {
            int i = y * (subdiv + 1) + x;   // indices relatifs à la face (pas de startIndex)

            faceTriangles.Add(i);
            faceTriangles.Add(i + 1);
            faceTriangles.Add(i + subdiv + 1);

            faceTriangles.Add(i + 1);
            faceTriangles.Add(i + subdiv + 2);
            faceTriangles.Add(i + subdiv + 1);
        }
    }

    return new Face(faceVertices, faceTriangles);
}

static protected Face GenerateFace(int subdiv, Vector3 normal, Vector3 axisU, Vector3 axisV,
                            Vector3 center, float size)
    {
        var faceVertices  = new List<Vector3>();
        var faceTriangles = new List<int>();

        for (int y = 0; y <= subdiv; y++)
        {
            for (int x = 0; x <= subdiv; x++)
            {
                float u = ((float)x / subdiv - 0.5f) * size;   
                float v = ((float)y / subdiv - 0.5f) * size;

                faceVertices.Add(center + normal * (size * 0.5f) + axisU * u + axisV * v);
            }
        }

        for (int y = 0; y < subdiv; y++)
        {
            for (int x = 0; x < subdiv; x++)
            {
                int i = y * (subdiv + 1) + x;

                faceTriangles.Add(i);
                faceTriangles.Add(i + 1);
                faceTriangles.Add(i + subdiv + 1);

                faceTriangles.Add(i + 1);
                faceTriangles.Add(i + subdiv + 2);
                faceTriangles.Add(i + subdiv + 1);
            }
        }

        return new Face(faceVertices, faceTriangles);
    }    
}
