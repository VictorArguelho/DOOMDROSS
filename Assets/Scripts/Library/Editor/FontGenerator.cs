using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class FontGenerator : EditorWindow
{
    [Header("Config")]
    [SerializeField] private FontConfig _font;

    [Header("Spritesheets")]
    [SerializeField] private Texture2D _uppercase;
    [SerializeField] private Texture2D _lowercase;
    [SerializeField] private Texture2D _numbers;

    [MenuItem("Tools/Font Generator")]
    private static void Open()
    {
        GetWindow<FontGenerator>("Font Generator");
    }

    private void OnGUI()
    {
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Config", EditorStyles.boldLabel);
        _font = (FontConfig)EditorGUILayout.ObjectField(
            "Font",
            _font,
            typeof(FontConfig),
            false
        );

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Spritesheets", EditorStyles.boldLabel);

        _uppercase = (Texture2D)EditorGUILayout.ObjectField(
            "Uppercase",
            _uppercase,
            typeof(Texture2D),
            false
        );

        _lowercase = (Texture2D)EditorGUILayout.ObjectField(
            "Lowercase",
            _lowercase,
            typeof(Texture2D),
            false
        );

        _numbers = (Texture2D)EditorGUILayout.ObjectField(
            "Numbers",
            _numbers,
            typeof(Texture2D),
            false
        );

        EditorGUILayout.Space();

        GUI.enabled = _font != null;

        if (GUILayout.Button("Generate Font"))
            Generate();

        GUI.enabled = true;
    }

    private void Generate()
    {
        if (!Validate())
            return;

        Undo.RecordObject(_font, "Generate Font");

        _font.ClearSprites();

        GenerateCategory(_uppercase, 'A');
        GenerateCategory(_lowercase, 'a');
        GenerateCategory(_numbers, '0');

        EditorUtility.SetDirty(_font);
        AssetDatabase.SaveAssets();

        UnityEngine.Debug.Log($"Font '{_font.name}' generated successfully!");
    }

    private bool Validate()
    {
        if (_font == null)
        {
            UnityEngine.Debug.LogError("FontConfig is missing!");
            return false;
        }

        if (_uppercase == null || _lowercase == null || _numbers == null)
        {
            UnityEngine.Debug.LogError("One or more spritesheets are missing!");
            return false;
        }

        return true;
    }

    private void GenerateCategory(Texture2D texture, char initialCharacter)
    {
        string path = AssetDatabase.GetAssetPath(texture);

        var sprites = AssetDatabase
            .LoadAllAssetsAtPath(path)
            .OfType<Sprite>()
            .Select(sprite => new
            {
                Sprite = sprite,
                Index = GetSpriteIndex(sprite.name)
            })
            .OrderBy(item => item.Index)
            .ToArray();

        for (int i = 0; i < sprites.Length; i++)
        {
            char character = (char)(initialCharacter + sprites[i].Index);

            _font.AddSprite(character, sprites[i].Sprite);
        }
    }

    private int GetSpriteIndex(string spriteName)
    {
        string[] parts = spriteName.Split('_');

        if (parts.Length < 2 || !int.TryParse(parts[^1], out int index))
            throw new FormatException(
                $"Invalid sprite name: '{spriteName}'. Expected format: Category_Index."
            );

        return index;
    }
}