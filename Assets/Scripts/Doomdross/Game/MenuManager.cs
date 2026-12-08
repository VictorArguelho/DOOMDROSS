using System;
using UnityEngine;

public class MenuManager : PausableBehaviour
{
    private const float FORWARD_TIME = 0.5f;
    private const float FORWARD_SCALE = 1.7f;
    private const float FORWARD_MOTION = 3f;
    private const float FORWARD_BUTTON_MOTION = 7f;

    private const float TOWARD_TIME = 0.8f;
    private const float TOWARD_MOTION = 7f;

    private const float ZOOM_TIME = 0.6f;
    private const float ZOOM_CAMERA_SIZE = 0.15f;
    private const float CAMERA_Z_POSITION = -10f;

    private static readonly Vector2 ZOOM_CAMERA_POSITION = new(0.75f, 2.79f);

    [SerializeField] private GameObject _transition;
    [SerializeField] private Transform _logo;
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _optionsButton;

    private Camera _camera;

    private Vector3 _startLogoPosition;
    private Vector3 _startLogoScale;
    private Vector3 _startPlayButtonPosition;
    private Vector3 _startOptionsButtonPosition;

    private Cooldown _forwardCooldown;
    private Cooldown _towardCooldown;
    private Cooldown _zoomCooldown;

    public static event Action OnPlayButtonPressed;
    public static event Action OnCameraStartMoving;

    protected override void Awake()
    {
        base.Awake();

        _camera = Camera.main;

        _forwardCooldown = CreateCooldown(FORWARD_TIME);
        _towardCooldown = CreateCooldown(TOWARD_TIME);
        _zoomCooldown = CreateCooldown(ZOOM_TIME);

        _playButton.OnPressed += HandlePlayButtonPressed;
    }

    protected override void Update()
    {
        base.Update();

        UpdateForwardAnimation();
        UpdateTowardAnimation();
        UpdateZoomAnimation();
    }

    private void UpdateForwardAnimation()
    {
        if (!_forwardCooldown.IsOnCooldown)
            return;

        float progress = _forwardCooldown.Progress;

        _logo.position = _startLogoPosition + Vector3.down *
            Mathf.SmoothStep(0f, FORWARD_MOTION, progress);

        _logo.localScale = Vector3.Lerp(
            _startLogoScale,
            _startLogoScale * FORWARD_SCALE,
            Mathf.SmoothStep(0f, 1f, progress)
        );

        _playButton.transform.position = _startPlayButtonPosition + Vector3.down *
            Mathf.SmoothStep(0f, FORWARD_BUTTON_MOTION, progress);

        _optionsButton.transform.position = _startOptionsButtonPosition + Vector3.down *
            Mathf.SmoothStep(0f, FORWARD_BUTTON_MOTION, progress);
    }

    private void UpdateTowardAnimation()
    {
        if (!_towardCooldown.IsOnCooldown)
            return;

        float progress = _towardCooldown.Progress;
        float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

        _logo.position = _startLogoPosition + Vector3.down * FORWARD_MOTION +
            Vector3.up * Mathf.SmoothStep(0f, TOWARD_MOTION, progress);

        _logo.localScale = Vector3.Lerp(
            _startLogoScale * FORWARD_SCALE,
            _startLogoScale,
            smoothProgress
        );
    }

    private void UpdateZoomAnimation()
    {
        if (!_zoomCooldown.IsOnCooldown)
            return;

        float progress = Mathf.SmoothStep(0f, 1f, _zoomCooldown.Progress);

        _camera.orthographicSize = Mathf.Lerp(
            5f,
            ZOOM_CAMERA_SIZE,
            progress
        );

        Vector2 cameraPosition = Vector2.Lerp(
            Vector2.zero,
            ZOOM_CAMERA_POSITION,
            progress
        );

        _camera.transform.position = new Vector3(
            cameraPosition.x,
            cameraPosition.y,
            CAMERA_Z_POSITION
        );
    }

    private void HandleStartAnimation()
    {
        CursorManager.Instance.gameObject.SetActive(false);

        SaveObjectsInfo();

        _forwardCooldown.OnCooldownEnd += HandleToward;
        _forwardCooldown.StartCooldown();
    }

    private void HandleToward()
    {
        _towardCooldown.OnCooldownEnd += HandleZoom;
        _towardCooldown.StartCooldown();
    }

    private void HandleZoom()
    {
        _zoomCooldown.OnCooldownEnd += HandleAnimationEnd;
        _zoomCooldown.StartCooldown();

        OnCameraStartMoving?.Invoke();
    }

    private void HandleAnimationEnd()
    {
        _transition.SetActive(true);
        GlobalManager.ToGame();
    }

    private void HandlePlayButtonPressed(MouseButtonCode button)
    {
        if (button != MouseButtonCode.LeftButton)
            return;

        OnPlayButtonPressed?.Invoke();
        HandleStartAnimation();
    }

    private void SaveObjectsInfo()
    {
        _startLogoPosition = _logo.position;
        _startLogoScale = _logo.localScale;

        _startPlayButtonPosition = _playButton.transform.position;
        _startOptionsButtonPosition = _optionsButton.transform.position;
    }
}