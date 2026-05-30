using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Cell))]
public class CellDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        position = EditorGUI.PrefixLabel(position, label);

        float fieldWidth = (position.width - 2f) / 2f;
        Rect xRect = new Rect(position.x, position.y, fieldWidth, position.height);
        Rect yRect = new Rect(position.x + fieldWidth + 2f, position.y, fieldWidth, position.height);

        SerializedProperty xProp = property.FindPropertyRelative("x");
        SerializedProperty yProp = property.FindPropertyRelative("y");

        EditorGUIUtility.labelWidth = 12f;
        EditorGUI.PropertyField(xRect, xProp, new GUIContent("x"));
        EditorGUI.PropertyField(yRect, yProp, new GUIContent("y"));

        EditorGUI.EndProperty();
    }
}