using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private Floor _floor;
    [SerializeField] private FloorConfig _floorConfig;


    private void Start()
    {
        _floor.Generate(_floorConfig);
        InputManager.Instance.OnTogglePause += () => PauseManager.TogglePause();
    }
}