using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class TextDrawer : MonoBehaviour
{
    [SerializeField] private SortingLayerField _sortingLayer;
    [SerializeField] private int _orderInLayer;
    [SerializeField] private Vector2 _textBox;

    [SerializeField, TextArea] private string _text;
    [SerializeField] private FontConfig _font;
    [SerializeField] private Color _color;
    [SerializeField, Min(0f)] private float _fontSize;

    [SerializeField] private AlignmentCode _alignment;
    [SerializeField] private float _letterSpacing;
    [SerializeField] private float _lineSpacing;

    public SortingLayerField SortingLayer
    {
        get => _sortingLayer;
        set
        {
            if (_sortingLayer == value) return;

            _sortingLayer = value;
            Draw();
        }
    }

    public int OrderInLayer
    {
        get => _orderInLayer;
        set
        {
            if (_orderInLayer == value) return;

            _orderInLayer = value;
            Draw();
        }
    }

    public Vector2 TextBox
    {
        get => _textBox;
        set
        {
            if (_textBox == value) return;

            _textBox = value;
            Draw();
        }
    }

    public string Text
    {
        get => _text;
        set
        {
            if (_text == value) return;

            _text = value;
            Draw();
        }
    }

    public FontConfig Font
    {
        get => _font;
        set
        {
            if (_font == value) return;

            _font = value;
            Draw();
        }
    }

    public Color Color
    {
        get => _color;
        set
        {
            if (_color == value) return;

            _color = value;
            Draw();
        }
    }

    public float FontSize
    {
        get => _fontSize / 100f;
        set
        {
            value = Mathf.Max(0f, value);
            if (_fontSize == value) return;

            _fontSize = value;
            Draw();
        }
    }

    public AlignmentCode Alignment
    {
        get => _alignment;
        set
        {
            if (_alignment == value) return;

            _alignment = value;
            Draw();
        }
    }

    public float LetterSpacing
    {
        get => _letterSpacing * FontSize / 10f;
        set
        {
            value = Mathf.Max(0f, value);
            if (_letterSpacing == value) return;

            _letterSpacing = value;
            Draw();
        }
    }

    public float LineSpacing
    {
        get => _lineSpacing * FontSize / 10f;
        set
        {
            value = Mathf.Max(0f, value);
            if (_lineSpacing == value) return;

            _lineSpacing = value;
            Draw();
        }
    }

    private float LetterAdvance => FontSize + LetterSpacing;
    private float LineAdvance => FontSize + LineSpacing;

    private float HalfLetterSize => FontSize / 2f;
    private int LettersPerRow =>
    LetterAdvance > 0f
        ? Mathf.Max(1, Mathf.FloorToInt(
            (TextBox.x + LetterSpacing) / LetterAdvance
        ))
        : 1;


    private void OnValidate()
    {
#if UNITY_EDITOR
        EditorApplication.delayCall += DelayedDraw;
#endif
    }

#if UNITY_EDITOR
    private void DelayedDraw()
    {
        if (this == null || !enabled)
            return;

        if (_font == null)
            return;

        Draw();
    }
#endif

    private void Draw()
    {
        Clear();

        var rows = GetRows();

        for (int i = 0; i < rows.Length; i++)
            DrawRow(rows[i], i);
    }

    private void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
    }

    private void DrawRow(string text, int index)
    {
        if (text.Length == 0)
            return;

        var row = SpawnRow(text, index);

        for (int i = 0; i < text.Length; i++)
            SpawnLetter(text[i], i, row);

        row.localScale = Vector2.one;
    }

    private Transform SpawnRow(string text, int index)
    {
        var row = new GameObject($"Line_{index}").transform;
        row.SetParent(transform, false);

        var letterWidth = text.Length * FontSize;
        var spacingWidth = Mathf.Max(0, text.Length - 1) * LetterSpacing;
        var textWidth = letterWidth + spacingWidth;
        var blankSpace = TextBox.x - textWidth;

        var positionX = -TextBox.x / 2f;

        if (Alignment == AlignmentCode.Center)
            positionX += blankSpace / 2f;

        if (Alignment == AlignmentCode.Right)
            positionX += blankSpace;

        var lineOffset = LineAdvance * index;
        var verticalOrigin = TextBox.y / 2;

        var positionY = verticalOrigin - lineOffset + HalfLetterSize;

        row.localPosition = new(
            positionX,
            positionY,
            0f
        );

        return row;
    }

    private void SpawnLetter(char chr, int index, Transform row)
    {
        var letter = new GameObject($"Letter_{chr}").transform;
        letter.SetParent(row, false);

        letter.localPosition = new(
            HalfLetterSize + LetterAdvance * index,
            0f,
            0f
        );

        ConfigLetter(letter, chr);
    }

    private void ConfigLetter(Transform letter, char chr)
    {
        letter.localScale = Vector2.one * FontSize;

        var renderer = letter.gameObject.AddComponent<SpriteRenderer>();

        renderer.sprite = _font.GetSprite(chr);
        renderer.color = Color;
        renderer.sortingLayerID = SortingLayer;
        renderer.sortingOrder = OrderInLayer;
    }

    private string[] GetRows()
    {
        List<string> rows = new();

        foreach (var line in GetTextLines())
        {
            if (string.IsNullOrEmpty(line))
            {
                rows.Add(string.Empty);
                continue;
            }

            foreach (var row in SplitText(line, LettersPerRow))
                rows.Add(row);
        }

        return rows.ToArray();
    }
    private string[] GetTextLines() =>
        Text.Replace("\r\n", "\n").Split('\n');

    private string[] SplitText(string text, int chunkSize)
    {
        if (chunkSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(chunkSize));

        List<string> chunks = new();

        for (int i = 0; i < text.Length; i += chunkSize)
        {
            int length = Mathf.Min(chunkSize, text.Length - i);
            chunks.Add(text.Substring(i, length));
        }

        return chunks.ToArray();
    }
}