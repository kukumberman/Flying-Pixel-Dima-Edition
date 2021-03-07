using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

// https://catlikecoding.com/unity/tutorials/editor/custom-data/

[CustomPropertyDrawer(typeof(CurrencyAttribute))]
public class CurrencyAttributePropertyDrawer : PropertyDrawer
{
    private bool isInitialized = false;

    private string[] displayedOptions = new string[] { "Money", "Gold", "Diamonds" };

    private SerializedProperty amountProperty = null;
    private SerializedProperty nameProperty = null;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (!isInitialized) Initialize(property);

        label = EditorGUI.BeginProperty(position, label, property);

        Rect contentPosition = EditorGUI.PrefixLabel(position, label);

        var rects = GetHorizontalRects(contentPosition, 2, 10);

        if (amountProperty != null)
        {
            amountProperty.intValue = EditorGUI.IntField(rects[0], amountProperty.intValue);
        }

        if (nameProperty != null)
        {
            int index = System.Array.IndexOf(displayedOptions, nameProperty.stringValue);
            if (index < 0) index = 0;
            int value = EditorGUI.Popup(rects[1], index, displayedOptions);
            nameProperty.stringValue = displayedOptions[value];
        }

        EditorGUI.EndProperty();
    }

    private void Initialize(SerializedProperty property)
    {
        //isInitialized = true;

        amountProperty = property.FindPropertyRelative("amount");
        nameProperty = property.FindPropertyRelative("name");
    }

    private void DrawRect(Rect rect, Color color, float alpha = 0.5f)
    {
        var oldColor = GUI.color;

        color.a = alpha;

        GUI.color = color;
        GUI.Box(rect, "");

        GUI.color = oldColor;
    }

    private Rect[] GetHorizontalRects(Rect container, int count, int spacing)
    {
        Rect[] rects = new Rect[count];

        float singleRectWidth = (container.width - (count - 1) * spacing) / count;

        for (int i = 0; i < count; i++)
        {
            Rect rect = new Rect()
            {
                x = container.x + i * singleRectWidth + i * spacing,
                y = container.y,
                width = singleRectWidth,
                height = container.height,
            };

            rects[i] = rect;
        }

        return rects;
    }

    private void DemoRects(Rect container)
    {
        int count = 3;

        var rects = GetHorizontalRects(container, count, 10);

        for (int i = 0; i < rects.Length; i++)
        {
            EditorGUI.IntField(rects[i], i);
            DrawRect(rects[i], Color.red);
        }

        DrawRect(container, Color.green);
    }
}
