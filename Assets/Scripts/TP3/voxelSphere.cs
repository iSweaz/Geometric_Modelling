using System;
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
    [NonSerialized] public Vector3[]  sphereVertices;
    [NonSerialized] public int[]      sphereTriangles;
    [NonSerialized] public int        spheresubdiv;
                    public float      radius = .5f;
                    public Vector3    center;
                    private Vector3   scatterCenter = Vector3.zero;


    public VoxelSphere(int spheresubdiv, float radius, float min, float step) : base(spheresubdiv)
    {
        this.radius = radius;
        this.spheresubdiv = spheresubdiv;
        Create_Centered_Scatter_Point(min, step);        
    }

    public VoxelSphere(int spheresubdiv, float radius, Vector3 center) : base(1)
    {
        this.spheresubdiv = Mathf.Clamp(spheresubdiv, 0, 8);
        this.radius = radius;
        this.center = center;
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

}

