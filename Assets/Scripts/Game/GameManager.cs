public class GameManager : Singleton<GameManager>
{
    private void Start()
    {
        InputManager.Instance.OnTogglePause += PauseManager.TogglePause;
    }
}