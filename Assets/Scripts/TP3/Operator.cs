using System.Collections.Generic;
using UnityEngine;

public class Operator
{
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
                    Vector3 corner = cubeCenter + new Vector3(x, y, z) * (cubeSize / 2f);

                    maxDistance = Mathf.Max(maxDistance, (corner - sphereCenter).sqrMagnitude);
                }

        if (maxDistance <= radius * radius)
            return SphereCubeRelation.Inside;

        return SphereCubeRelation.Intersecting;
    }

    public static SphereCubeRelation CheckUnion(List<VoxelSphere> spheres, Vector3 cubeCenter, float cubeSize)
    {
        bool anyIntersecting = false;

        foreach (var s in spheres)
        {
            var r = CheckSphereCube(s.center, s.radius, cubeCenter, cubeSize);

            if (r == SphereCubeRelation.Inside) return SphereCubeRelation.Inside;
            if (r == SphereCubeRelation.Intersecting) anyIntersecting = true;
        }

        return anyIntersecting ? SphereCubeRelation.Intersecting : SphereCubeRelation.Outside;
    }

    public static SphereCubeRelation CheckIntersection(List<VoxelSphere> spheres, Vector3 cubeCenter, float cubeSize)
    {
        bool allInside = true;

        foreach (var s in spheres)
        {
            var r = CheckSphereCube(s.center, s.radius, cubeCenter, cubeSize);

            if (r == SphereCubeRelation.Outside) return SphereCubeRelation.Outside;   
            if (r == SphereCubeRelation.Intersecting) allInside = false;
        }

        return allInside ? SphereCubeRelation.Inside : SphereCubeRelation.Intersecting;
    }
}