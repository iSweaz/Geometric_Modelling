    using System.Collections.Generic;
    using UnityEngine;
    using System.Linq;
    using UnityEditor;
    using System;

public enum OperatorMode
    {
        Union,
        Intersect
    }

    [RequireComponent(typeof(MeshRenderer),typeof(MeshFilter))]
    [ExecuteInEditMode]
    public class MB_Volume : MonoBehaviour
    {
        [Header("Box parameters")]
        [Delayed] public float      spaceDimension = 2f;
                public OperatorMode OperatorMode;
        [Range(0, 8)] public int    subdiv = 4;  
        [Delayed] public float      CubeSize = .5f;
        [Delayed] public int        visibilityTreshold= 50;
        

        
        
        [Header("New sphere")]
        public Material material;
        public Vector3  center;
        [Delayed] public float radius = .5f;
        public List<VoxelSphere> spheres = new List<VoxelSphere>();

        private Mesh _mesh;
        private MeshFilter _meshFilter;
        private List<Cube> _cubes = new List<Cube>();

    #region Mesh creation 

        void RebuildMesh()
        {
            _cubes.Clear();                                              
            Octree root = new Octree(Vector3.zero, spaceDimension);      
            GenerateOctree(root, 0, Math.Clamp(subdiv, 0, 8), CubeSize);

            buildMesh();
        } 
        
        void buildMesh()
        {
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();

            foreach (var cube in _cubes)
            {   
                if(cube.cubeVisibility < visibilityTreshold)
                    continue;
                int offset = vertices.Count;
                vertices.AddRange(cube.GetVertices());
                foreach (int t in cube.GetTriangles())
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

            _meshFilter = GetComponent<MeshFilter>();
            if (_meshFilter == null)
                _meshFilter = gameObject.AddComponent<MeshFilter>();
            _meshFilter.sharedMesh = _mesh;

            GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        public void GenerateOctree(Octree node, int depth, int maxDepth, float cubeSize = 1)
        {
            float half = spaceDimension / 2f;
            float h = node.size / 2f;
            if (node.center.x - h >= half  || node.center.x + h <= -half ||
                node.center.y - h >= half  || node.center.y + h <= -half ||
                node.center.z - h >= half  || node.center.z + h <= -half)
                return;

            SphereCubeRelation relation;
            switch (OperatorMode) 
            {
                case OperatorMode.Intersect:
                    relation = Operator.CheckIntersection(spheres, node.center, node.size);
                    break;
                default:
                    relation = Operator.CheckUnion(spheres, node.center, node.size);
                    break;
            }
            
            if (relation == SphereCubeRelation.Outside)
                return;

            if (relation == SphereCubeRelation.Intersecting && depth < maxDepth)
            {
                node.Subdivide();

                foreach (var child in node.children)
                    GenerateOctree(child, depth + 1, maxDepth, cubeSize);
                return;
            }

            _cubes.Add(new Cube(1, node.center, node.size * cubeSize));
        }

    #endregion

    #region Spheres

        public void AddVoxelSphere()
        {
            spheres.Add(new VoxelSphere(subdiv, radius, center));
            RebuildMesh();
        }
        
        public void RemoveLastVoxelSphere()
        {
            if(spheres.Count() > 0)
                spheres.Remove(spheres.Last());
            RebuildMesh();
        }

    #endregion
       

    #region Brush

        public void PaintVoxel(Vector3 center, float brushRadius, int brushWeight)
        {
            for (int i = 0; i < _cubes.Count; i++)
            {
                var c = _cubes[i];
                var relation = Operator.CheckSphereCube(center, brushRadius, c.cubeCenter, c.cubeSize);
                if (relation == SphereCubeRelation.Outside) continue;

                int weight = relation == SphereCubeRelation.Intersecting ? brushWeight / 2 : brushWeight;
                c.cubeVisibility = Mathf.Clamp(c.cubeVisibility + weight, 0, 100);
            }
            buildMesh();
        }

    #endregion

    
    #region Editor
    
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
    #endregion 
