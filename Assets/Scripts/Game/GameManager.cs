using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    private static readonly Vector2 ROOM_SIZE = new(18f, 10f);
    private static readonly Vector2 ROOM_ENTRY_OFFSET = new(7.5f, 3f);

    private void Start()
    {
        InputManager.OnTogglePause += PauseManager.TogglePause;

        MapManager.OnRoomChange += HandleRoomChange;
    }

    protected override void Update()
    {
        base.Update();

        Player.IsAbleToMove = !CameraManager.IsMoving;
    }

    private void HandleRoomChange(Vector2Int position, Direction direction)
    {
        CameraManager.MoveCamera(
            -direction,
            ROOM_SIZE
        );

        Player.Instance.transform.position =
            position * ROOM_SIZE +
            direction * ROOM_ENTRY_OFFSET;
    }
}