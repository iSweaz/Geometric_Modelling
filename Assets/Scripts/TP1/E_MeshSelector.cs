using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MB_VariableEditor))]
public class E_MeshSelector : Editor
{
    MB_VariableEditor _selector;
    void OnEnable()
    {
        _selector = (MB_VariableEditor)target;
    }
    public override void OnInspectorGUI()
    {
        _selector.mesh = (MeshType)EditorGUILayout.EnumPopup("MeshType", _selector.mesh);
        switch(_selector.mesh)
        {
            case MeshType.SubDivPlane :
                _selector.width = EditorGUILayout.FloatField("Largeur du plan", _selector.width);
                _selector.height = EditorGUILayout.FloatField("Hauteur du plan", _selector.height);
                _selector.lignes = EditorGUILayout.IntField("Nombre de lignes", _selector.lignes);
                _selector.colonnes = EditorGUILayout.IntField("Nombre de colonnes", _selector.colonnes);
                break;        
            case MeshType.Cylinder : 
                _selector.m = EditorGUILayout.IntField("Nombre de vertices", _selector.m);
                break;
            case MeshType.Sphere : 
                _selector.m = EditorGUILayout.IntField("Nombre de vertices", _selector.m);
                break;
            case MeshType.Cone : 
                _selector.m = EditorGUILayout.IntField("Nombre de vertices", _selector.m);
                break;
        }
    }
}