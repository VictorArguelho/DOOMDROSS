using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Font", menuName = "Text/Font")]
public class FontConfig : ScriptableObject
{
    [Header("Config")]
    [SerializeField] private SerializableDictionary<char, Sprite> _sprites;
    [SerializeField] private Sprite _notFoundSprite;

    private Dictionary<char, Sprite> Sprites => _sprites.Dictionary;

    public Sprite GetSprite(char letter)
    {
        if (Sprites.ContainsKey(letter))
            return Sprites[letter];

        return _notFoundSprite;
    }

    public void ClearSprites() =>
        _sprites.Clear();

    public void AddSprite(char character, Sprite sprite) =>
        _sprites.Add(character, sprite);
}