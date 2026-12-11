
using System.Collections.Generic;
using UnityEngine;

public class Octree
{
    public Vector3 center;
    public float size;

    public List<Octree> children;
    
    public Octree(Vector3 center, float size)
    {
        this.center = center;
        this.size = size;
        children = new List<Octree>();
    }

    public bool IsLeaf => children.Count == 0;

    public void Subdivide()
    {
        float childSize = size / 2f;
        float offset = size / 4f;

        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 childCenter = center + new Vector3(
                        x * offset,
                        y * offset,
                        z * offset
                    );

                    children.Add(new Octree(childCenter, childSize));
                }
    }
}
