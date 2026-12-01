using System;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    public event Action OnDropGun;
    public event Action OnTogglePause;

    public static Direction GetPlayerMovementInput()
    {
        var horizontal = Input.GetAxisRaw("Horizontal");
        var vertical = Input.GetAxisRaw("Vertical");
        return new Direction(new Vector2(horizontal, vertical));
    }

    public static Vector2 GetMousePosition() =>
        Camera.main.ScreenToWorldPoint(Input.mousePosition);

    public static Direction GetPlayerToMouseDirection(Vector2 playerPosition) =>
        new(GetMousePosition() - playerPosition);

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.P))
            OnTogglePause?.Invoke();
    }

    protected override void UnpausedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            OnDropGun?.Invoke();
    }
}