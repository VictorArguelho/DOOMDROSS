using UnityEngine;

[CreateAssetMenu(fileName = "Config", menuName = "Text/Config")]
public class TextConfig : ScriptableObject
{
    [Header("Config")]
    [SerializeField] private FontConfig _font;
    [SerializeField] private float _lineSize;
    [SerializeField] private float _fontSize;
    [SerializeField] private float _letterSpacing;
    [SerializeField] private float _lineSpacing;
    [SerializeField] private AlignmentCode _alignment;
    [SerializeField] private Color _color;

    public FontConfig Font => _font;
    public float LineSize => _lineSize;
    public float FontSize => _fontSize;
    public float LetterSpacing => _letterSpacing * _fontSize;
    public float LineSpacing => _lineSpacing * _fontSize;
    public AlignmentCode Alignment => _alignment;
    public Color Color => _color;

    public int LettersPerLine
    {
        get
        {
            if (LetterSpacing >= LineSize)
                return 1;

            return Mathf.FloorToInt(LineSize / LetterSpacing);
        }
    }
}