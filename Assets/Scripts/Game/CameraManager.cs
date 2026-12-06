using System;
using UnityEngine;

public class CameraManager : Singleton<CameraManager>
{
    private const float CAMERA_DEPTH = -10f;

    private Camera _camera;
    private Cooldown _cameraMoveTime;

    private Vector2 _cameraLastPosition;
    private Vector2 _cameraPosition;

    public static event Action OnCameraStopMoving;

    protected override void Awake()
    {
        base.Awake();

        _camera = Camera.main;

        _cameraPosition = _camera.transform.position;
        _cameraLastPosition = _cameraPosition;

        _cameraMoveTime = CreateCooldown(0.2f);
        _cameraMoveTime.OnCooldownEnd += () => OnCameraStopMoving?.Invoke();
    }

    protected override void UnpausedUpdate()
    {
        var newPosition = Vector2.Lerp(
            _cameraLastPosition,
            _cameraPosition,
            _cameraMoveTime.Progress
        );

        _camera.transform.position = new(
            newPosition.x,
            newPosition.y,
            CAMERA_DEPTH
        );
    }

    public static void MoveCamera(Direction direction, Vector2 amount) =>
        Instance.LocalMoveCamera(direction, amount);

    private void LocalMoveCamera(Direction direction, Vector2 amount)
    {
        _cameraLastPosition = _camera.transform.position;
        _cameraPosition += direction * amount;

        _cameraMoveTime.RestartCooldown();
    }
}