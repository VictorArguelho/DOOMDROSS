using System;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    private static Camera _camera;

    public static bool ReadKeys { get; set; } = true;

    public static event Action OnAttack;
    public static event Action OnReload;
    public static event Action OnSwitchWeapon;
    public static event Action OnDropWeapon;

    public static event Action OnTogglePause;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);

        _camera = Camera.main;
    }

    public static Direction GetPlayerMovementInput()
    {
        if (!ReadKeys)
            return Direction.Zero;

        var horizontal = Input.GetAxisRaw("Horizontal");
        var vertical = Input.GetAxisRaw("Vertical");
        return new Direction(new Vector2(horizontal, vertical));
    }

    public static Vector2 GetMousePosition() =>
        _camera.ScreenToWorldPoint(Input.mousePosition);

    public static Direction GetPlayerToMouseDirection() =>
        new(GetMousePosition() - (Vector2)Player.Instance.transform.position);

    protected override void Update()
    {
        base.Update();

        if (!ReadKeys)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
            OnTogglePause?.Invoke();
    }

    protected override void UnpausedUpdate()
    {
        if (!ReadKeys)
            return;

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