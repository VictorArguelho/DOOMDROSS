using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SortingLayerField))]
public class SortingLayerFieldDrawer : PropertyDrawer
{
    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        var idProperty = property.FindPropertyRelative("_id");

        var layers = SortingLayer.layers;
        var names = layers.Select(layer => layer.name).ToArray();

        var index = System.Array.FindIndex(
            layers,
            layer => layer.id == idProperty.intValue
        );

        index = EditorGUI.Popup(position, label.text, index, names);

        if (index >= 0)
            idProperty.intValue = layers[index].id;
    }
}