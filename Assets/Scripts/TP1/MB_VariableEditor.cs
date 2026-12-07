using UnityEngine;

public enum MeshType
{
    SubDivPlane,
    Cylinder,
    Sphere,
    Cone
}

/// <summary>
/// Test de sélection de mesh par énumérateur ; pas faisable avec des classe en monobehaviour il faudrait tout refaire. 
/// </summary>
[RequireComponent(typeof(MeshRenderer),typeof(MeshFilter))]
[ExecuteInEditMode]
public class MB_VariableEditor : MonoBehaviour
{
    [Delayed] public MeshType   mesh;
    [Delayed] public int        m = 16;
    [Delayed] public int        p = 2 ; //divisions horizontales de la sphère.
    [Delayed] public float      width = 3f;
    [Delayed] public float      height = 2f;    
    [Delayed] public float      radius = 1f;
    [Delayed] public int        lignes = 4; 
    [Delayed] public int        colonnes = 4;

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;


    // void OnValidate()
    // {
    //     switch (mesh)
    //     {
    //         case MeshType.SubDivPlane :
    //             new MB_PlaneSubdiv(lignes,colonnes,width,height);
    //             break;        
    //         case MeshType.Cylinder : 
    //             break;
    //         case MeshType.Sphere : 
    //             break;
    //         case MeshType.Cone : 
    //             break;
    //     }
    // }


}
