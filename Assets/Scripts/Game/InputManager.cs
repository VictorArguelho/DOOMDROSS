using UnityEngine;

public static class InputManager
{
    public static Vector2 GetPlayerMovementInput()
    {
        var horizontal = Input.GetAxisRaw("Horizontal");
        var vertical = Input.GetAxisRaw("Vertical");
        return new Vector2(horizontal, vertical);
    }
}