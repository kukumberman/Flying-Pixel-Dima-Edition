using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(CurrencyAttribute))]
public class CurrencyAttributePropertyDrawer : PropertyDrawer
{
    private bool isInitialized = false;

    private string[] displayedOptions = null;

    private Storage storage = null;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        isInitialized = Initialize(property);

        if (isInitialized)
        {
            DrawProperty(position, property, label);
        }
        else
        {
            EditorGUI.LabelField(position, label, new GUIContent("Not successfully initialized!"), EditorStyles.helpBox);
        }
    }

    private bool Initialize(SerializedProperty property)
    {
        storage = Object.FindObjectOfType<Storage>();

        if (storage && storage.CurrencyDatabase)
        {
            displayedOptions = storage.CurrencyDatabase.GetNames();

            return true;
        }

        return false;
    }

    private void DrawProperty(Rect position, SerializedProperty property, GUIContent label)
    {
        label = EditorGUI.BeginProperty(position, label, property);

        int index = System.Array.IndexOf(displayedOptions, property.stringValue);
        if (index < 0) index = 0;
        int value = EditorGUI.Popup(position, label.text, index, displayedOptions);
        property.stringValue = displayedOptions[value];

        EditorGUI.EndProperty();
    }
}
