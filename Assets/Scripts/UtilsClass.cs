using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using UnityEditor;

[CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
public class ReadOnlyDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(
        SerializedProperty property,
        GUIContent label)
    {
    return EditorGUI.GetPropertyHeight(property, label, true);
    }
    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        GUI.enabled = false;
        EditorGUI.PropertyField(position, property, label, true);
        GUI.enabled = true;
    }
}
#endif
public class ReadOnlyAttribute : PropertyAttribute  { }

public class UtilsClass
{
    
    public static Vector3 GetWolrdMousePoition()
    {
        Vector3 screenPos = Mouse.current.position.ReadValue();
        screenPos.z = -Camera.main.transform.position.z;

        return Camera.main.ScreenToWorldPoint(screenPos);
    }

    public static Vector2 GetMouseWindowPosition()
    {
        return new MouseEnterWindowEvent().mousePosition;
    }

    public static IEventHandler GetMouseTarget()
    {
        return new MouseEnterWindowEvent().currentTarget;
    }

    // Create Text in the World
    public static TextMeshPro CreateWorldText(
        string text,
        Transform parent = null,
        Vector3 localPosition = default(Vector3),
        int fontSize = 40,
        Color? color = null,
        TextAlignmentOptions textAlignment = TextAlignmentOptions.Left,
        int sortingOrder = 5000)
    {
        return CreateWorldText(
            parent,
            text,
            localPosition,
            fontSize,
            color ?? Color.white,
            textAlignment,
            sortingOrder
        );
    }


    // Create Text in the World
    public static TextMeshPro CreateWorldText(
        Transform parent,
        string text,
        Vector3 localPosition,
        int fontSize,
        Color color,
        TextAlignmentOptions textAlignment,
        int sortingOrder)
    {
        GameObject go = new GameObject("World_Text", typeof(TextMeshPro));

        Transform transform = go.transform;
        transform.SetParent(parent, true);
        transform.position = localPosition;
        transform.localScale = Vector3.one;

        TextMeshPro textMesh = go.GetComponent<TextMeshPro>();

        textMesh.text = text;
        textMesh.fontSize = fontSize;
        textMesh.color = color;
        textMesh.alignment = textAlignment;

        textMesh.GetComponent<MeshRenderer>().sortingOrder = sortingOrder;

        return textMesh;
    }
}





