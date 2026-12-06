using UnityEngine;

public class TextDrawer : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] bool _everRedraw;
    [SerializeField] string _text;
    [SerializeField] TextConfig _config;

    private string _realText;

#if UNITY_EDITOR
    private bool _needsRedraw;
#endif

    public string Text
    {
        get => _realText;

        set
        {
            if (_realText == value)
                return;

            _realText = value;
            DrawText();
        }
    }

    private void Start() =>
        Text = _text;

#if UNITY_EDITOR
    private void OnValidate()
    {
        _realText = _text;
        _needsRedraw = true;
    }

    private void Update()
    {
        if (_everRedraw)
            DrawText();

        if (!_needsRedraw)
            return;

        _needsRedraw = false;
        DrawText();
    }
#endif

    private void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
    }

    [ContextMenu("DrawText")]
    public void DrawText()
    {
        var currentScale = transform.localScale;
        transform.localScale = Vector2.one;
        Clear();
        for (int i = 0; i < Text.Length; i++)
            DrawLetter(Text[i], i);
        transform.localScale = currentScale;
    }

    private void DrawLetter(char c, int i)
    {
        var letter = ConfigLetter(c);
        letter.position =
            (Vector2)transform.position
            + GetLetterSpawnPosition(i, _config.Alignment);
    }

    private Transform ConfigLetter(char c)
    {
        var letter = SpawnLetter();

        letter.transform.SetParent(transform);
        letter.transform.localScale = Vector3.one * _config.FontSize;

        letter.sprite = _config.Font.GetSprite(c);
        letter.color = _config.Color;
        letter.sortingLayerName = "UI";

        return letter.transform;
    }

    private SpriteRenderer SpawnLetter() =>
        new GameObject("Letter").AddComponent<SpriteRenderer>();

    private Vector2 GetLetterSpawnPosition(int index, AlignmentCode alignment) =>
        new(
            GetLetterColumn(index, alignment) * _config.LetterSpacing,
            -GetLetterRow(index) * _config.LineSpacing
        );

    private float GetLetterColumn(int index, AlignmentCode alignment) =>
        alignment switch
        {
            AlignmentCode.Left => GetLetterColunmLeftAlignment(index),
            AlignmentCode.Right => GetLetterColumnRightAlignment(index),
            AlignmentCode.Center => GetLetterColumnCenterAlignment(index),
            _ => 0f
        };

    private float GetLetterColunmLeftAlignment(int index) =>
        GetLetterColumn(index) - _config.LettersPerLine / 2;


    private float GetLetterColumnRightAlignment(int index)
    {
        int columnInRow = GetLetterColumn(index);
        int lettersInRow = GetLettersInRow(GetLetterRow(index));

        int maxColumnIndex = _config.LettersPerLine - 1;
        int lastUsedColumnIndex = lettersInRow - 1;

        int rightAlignedColumn =
            maxColumnIndex - (lastUsedColumnIndex - columnInRow);

        return rightAlignedColumn - _config.LettersPerLine / 2f;
    }

    private float GetLetterColumnCenterAlignment(int index)
    {
        var column = GetLetterColumn(index);
        var rowLettersCount = GetLettersInRow(GetLetterRow(index));
        return GetCenteredPosition(column, rowLettersCount, 1);
    }

    private int GetLetterColumn(int index) =>
        index % _config.LettersPerLine;

    private int GetLetterRow(int index) =>
        index / _config.LettersPerLine;

    private int GetLettersInRow(int row)
    {
        int totalLetters = Text.Length;

        int start = row * _config.LettersPerLine;
        int remaining = totalLetters - start;

        return Mathf.Min(remaining, _config.LettersPerLine);
    }

    private float GetCenteredPosition(int elementIndex, int elementCount, float spacing)
    {
        if (elementCount <= 0)
            return 0f;

        elementIndex = Mathf.Clamp(elementIndex, 0, elementCount - 1);

        var totalWidth = (elementCount - 1) * spacing;
        float start = -totalWidth / 2;

        return start + elementIndex * spacing;
    }
}