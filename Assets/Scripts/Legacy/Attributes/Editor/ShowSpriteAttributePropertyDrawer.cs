using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(ShowSpriteAttribute))]
public class ShowSpriteAttributePropertyDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        bool isObject = property.propertyType == SerializedPropertyType.ObjectReference;

        if (isObject)
        {
            bool hasValue = property.objectReferenceValue != null;

            if (hasValue)
            {
                ShowSpriteAttribute attr = (ShowSpriteAttribute)attribute;
                int maxSize = attr.Size;

                return maxSize;
            }
            else
            {
                return base.GetPropertyHeight(property, label);
            }
        }
        else
        {
            return base.GetPropertyHeight(property, label);
        }
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        bool isObject = property.propertyType == SerializedPropertyType.ObjectReference;

        if (isObject)
        {
            bool hasValue = property.objectReferenceValue != null;

            if (hasValue)
            {
                bool supportedType = property.objectReferenceValue.GetType() == typeof(Sprite);

                if (supportedType)
                {
                    DrawProperty(position, property, label);
                }
                else
                {
                    EditorGUI.HelpBox(position, "Type is not suppored", MessageType.Warning);
                }
            }
            else
            {
                EditorGUI.PropertyField(position, property, label);
            }
        }
        else
        {
            EditorGUI.HelpBox(position, "Property should be an object", MessageType.Warning);
        }
    }

    private void DrawProperty(Rect position, SerializedProperty property, GUIContent label)
    {
        label = EditorGUI.BeginProperty(position, label, property);

        Rect contentPosition = EditorGUI.PrefixLabel(position, label);

        ShowSpriteAttribute attr = (ShowSpriteAttribute)attribute;
        int maxSize = attr.Size;

        contentPosition.width = maxSize;

        property.objectReferenceValue = EditorGUI.ObjectField(contentPosition, property.objectReferenceValue, typeof(Sprite), false);
    }

    private void DrawRect(Rect rect, Color color, float alpha = 0.5f)
    {
        var oldColor = GUI.color;

        color.a = alpha;

        GUI.color = color;
        GUI.Box(rect, "");

        GUI.color = oldColor;
    }
}
