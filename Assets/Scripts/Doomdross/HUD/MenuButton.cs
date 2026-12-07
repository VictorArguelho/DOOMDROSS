using UnityEngine;

[RequireComponent(typeof(Button))]
public class MenuButton : PausableBehaviour
{
    public const float SIZE_ON_MOUSE = 1.1f;
    public const float TRANSITION_TIME = 0.25f;

    private Button _button;
    private Cooldown _transition;
    private Vector2 _initialScale;

    protected override void Awake()
    {
        base.Awake();

        _button = GetComponent<Button>();
        _transition = CreateCooldown(TRANSITION_TIME);
        _initialScale = transform.localScale;

        _button.OnCursorEnter += () => _transition.RestartCooldown();
        _button.OnCursorExit += () => _transition.RestartCooldown();
    }

    protected override void Update()
    {
        base.Update();

        if (!_transition.IsOnCooldown)
            return;

        if (_button.IsMouseColliding)
            transform.localScale = _initialScale * Mathf.SmoothStep(1f, SIZE_ON_MOUSE, _transition.Progress);

        if (!_button.IsMouseColliding)
            transform.localScale = _initialScale * Mathf.SmoothStep(SIZE_ON_MOUSE, 1f, _transition.Progress);
    }
}