using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer),typeof(MeshFilter))]
[ExecuteInEditMode]
public class MB_Loader : MonoBehaviour
{
    private Mesh _mesh;
    private MeshFilter _meshFilter;
    private MeshRenderer _meshRenderer;

    public Color color;
    [Delayed]
    public string fileName;
    MeshOff meshOff = null;
    void OnValidate()
    {
        _meshFilter = GetComponent<MeshFilter>();
        _meshRenderer = GetComponent<MeshRenderer>();

        meshOff = new MeshOff();
        if(fileName =="")
            return;
        meshOff.LoadOffMesh(fileName, out _mesh);
        _meshFilter.sharedMesh = _mesh;

        Material mat = CreateMaterial.AddMaterial(color);
        mat.SetFloat("_WorkflowMode", 0f);
        mat.SetFloat("_Smoothness", 0f);
        _meshRenderer.sharedMaterials = new Material[] { mat };
    }

    public void GenerateDamageMesh()
    {
        if(meshOff == null)
            meshOff = new MeshOff();
        if(fileName == "")
            return; 
        meshOff.GenerateDamageMesh(fileName);
    }
}

[CustomEditor(typeof(MB_Loader))]
public class MB_LoaderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Generate damage mesh"))
        {
            MB_Loader loader = (MB_Loader)target;
            loader.GenerateDamageMesh();
        }

        EditorGUILayout.EndHorizontal();
    }
}