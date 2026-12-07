public static class UIManager
{
    public static bool IsMouseCollidingAnyButton { get; private set; }

    public static void RegisterButton(Button button)
    {
        button.OnCursorEnter += () => IsMouseCollidingAnyButton = true;
        button.OnCursorExit += () => IsMouseCollidingAnyButton = false;
    }
}