using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(GridShape))]
public class GridShapePropertyDrawer : PropertyDrawer
{
    private int cellSize = 16;

    private Vector2Int gridSize = Vector2Int.one * 3;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedProperty shape = property.FindPropertyRelative("shape");

        EditorGUI.BeginProperty(position, label, property);

        // Draw label
        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

        // Fix intent
        var indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 0;

        // Calculate rects
        var halfWidth = position.width / 2;
        var widthRect = new Rect(position.x, position.y, halfWidth, cellSize);
        var heightRect = new Rect(position.x + halfWidth, position.y, halfWidth, cellSize);

        // Width & Height
        //EditorGUIUtility.labelWidth = 40;
        //EditorGUI.PropertyField(widthRect, pWidth, new GUIContent("width"));
        //EditorGUI.PropertyField(heightRect, pHeight, new GUIContent("height"));

        // Draw grid
        //var width = pWidth.intValue;
        //var height = pHeight.intValue;
        //pShape.arraySize = width * height;

        for (int x = 0, width = gridSize.x; x < width; x++)
        {
            for (int y = 0, height = gridSize.y; y < height; y++)
            {
                int index = x + width * y;
                Rect rect = new Rect(position.x + (x * cellSize), position.y + cellSize + (y * cellSize), cellSize, cellSize);
                EditorGUI.PropertyField(rect, shape.GetArrayElementAtIndex(index), GUIContent.none);
            }
        }

        // Set indent back to what it was
        EditorGUI.indentLevel = indent;

        // End property
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = EditorGUI.GetPropertyHeight(property, label);
        //height += property.FindPropertyRelative("_height").intValue * cellSize;
        height += gridSize.y * cellSize;
        return height;
    }
}
