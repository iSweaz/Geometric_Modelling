using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
public class MB_Brush : MonoBehaviour
{
    [Delayed] public float brushRadius = 0.2f;
    [Delayed] public int   brushWeight = 15;
              public Color sphereColor = new Color(0,0.8f,0,0.4f);
              public Color wireSphereColor = new Color(0,0.8f,0);
              public MeshFilter[] targets;

    static MethodInfo s_IntersectRayMesh = typeof(HandleUtility).GetMethod(
        "IntersectRayMesh", BindingFlags.Static | BindingFlags.NonPublic);

    void OnEnable()  { SceneView.duringSceneGui += OnSceneGUI; }
    void OnDisable() { SceneView.duringSceneGui -= OnSceneGUI; }

    bool RaycastMeshes(Ray ray, out RaycastHit best, out MB_Volume volume)
    {
        best = default;
        volume = null;
        float bestDist = float.MaxValue;
        bool found = false;

        var filters = (targets != null && targets.Length > 0)
            ? targets
            : FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);

        foreach (var mf in filters)
        {
            if (mf == null || mf.sharedMesh == null) continue;

            var args = new object[] { ray, mf.sharedMesh, mf.transform.localToWorldMatrix, null };
            if ((bool)s_IntersectRayMesh.Invoke(null, args))
            {
                var hit = (RaycastHit)args[3];
                if (hit.distance < bestDist)
                {
                    bestDist = hit.distance;
                    best = hit;
                    volume = mf.GetComponent<MB_Volume>();
                    found = true;
                }
            }
        }
        return found;
    }


    //Come from https://github.com/Kellojo/GameObject-Brush/blob/master/Assets/GameObjectBrush/Scripts/Editor/GameObjectBrushEditor.cs#L365
    void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;
        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        bool hasHit = RaycastMeshes(ray, out RaycastHit hit, out MB_Volume volume);

        if (hasHit && volume == null)
            hasHit = false;

        if (hasHit)
        {
            Handles.color = e.shift ? new Color(1f, 0.4f, 0f, 0.4f) : sphereColor;            
            Handles.SphereHandleCap(0, hit.point, Quaternion.identity, brushRadius, EventType.Repaint);
            Handles.color = wireSphereColor;
            Handles.DrawWireDisc(hit.point, hit.normal, brushRadius);
        }

        // Bloque la sélection d'objets pendant qu'on peint
        if (e.type == EventType.Layout)
            HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

        if (e.button == 0 && !e.alt)
        {
            switch (e.type)
            {
                case EventType.MouseDown:                    
                    if (hasHit) Paint(hit, e.shift, volume);
                    e.Use();
                    break;

                case EventType.MouseDrag:
                    if (hasHit) Paint(hit, e.shift, volume);
                    e.Use();
                    break;
            }
        }

        //Redessine à chaque mouvement de souris.
        if (e.type == EventType.MouseMove)
            sceneView.Repaint();
    }
    
    void Paint(RaycastHit hit, bool erase, MB_Volume volume)
    {        
        if(erase)
            volume.PaintVoxel(hit.point, brushRadius, -brushWeight); 
        else
            volume.PaintVoxel(hit.point, brushRadius,  brushWeight);
    }
}