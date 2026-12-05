using System;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    private static Camera _camera;

    public event Action OnAttack;
    public event Action OnReload;
    public event Action OnSwitchWeapon;
    public event Action OnDropWeapon;

    public event Action OnTogglePause;

    protected override void Awake()
    {
        base.Awake();
        _camera = Camera.main;
    }

    public static Direction GetPlayerMovementInput()
    {
        var horizontal = Input.GetAxisRaw("Horizontal");
        var vertical = Input.GetAxisRaw("Vertical");
        return new Direction(new Vector2(horizontal, vertical));
    }

    public static Vector2 GetMousePosition() =>
        _camera.ScreenToWorldPoint(Input.mousePosition);

    public static Direction GetPlayerToMouseDirection(Vector2 playerPosition) =>
        new(GetMousePosition() - playerPosition);

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.Space))
            OnTogglePause?.Invoke();
    }

    protected override void UnpausedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            OnDropWeapon?.Invoke();

        if (Input.GetMouseButton(0))
            OnAttack?.Invoke();

        if (Input.GetKeyDown(KeyCode.R))
            OnReload?.Invoke();

        if (Input.GetKeyDown(KeyCode.Tab))
            OnSwitchWeapon?.Invoke();
    }
}