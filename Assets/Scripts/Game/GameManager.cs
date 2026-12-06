using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    private void Start()
    {
        InputManager.Instance.OnTogglePause += PauseManager.TogglePause;

        MapManager.Instance.OnRoomChange += HandleRoomChange;
        CameraManager.OnCameraStopMoving += () => Player.Instance.IsAbleToMove = true;
    }

    private void HandleRoomChange(Vector2Int position, Direction direction)
    {
        CameraManager.MoveCamera(-direction, new(18f, 10f));
        Player.Instance.transform.position = position * new Vector2(18f, 10f) + direction * new Vector2(7.5f, 3f);
        Player.Instance.IsAbleToMove = false;
    }
}