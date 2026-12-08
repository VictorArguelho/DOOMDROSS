using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public const float TRANSITION_FADEOUT_TIME = 1f;

    [SerializeField] private SpriteRenderer _transition;

    private Cooldown _transitionCooldown;

    private static readonly Vector2 ROOM_SIZE = new(18f, 10f);
    private static readonly Vector2 ROOM_ENTRY_OFFSET = new(7.5f, 3f);

    private void Start()
    {
        InputManager.OnTogglePause += PauseManager.TogglePause;

        MapManager.OnRoomChange += HandleRoomChange;

        _transitionCooldown = CreateCooldown(TRANSITION_FADEOUT_TIME);
        _transitionCooldown.StartCooldown();
    }

    private void OnDestroy()
    {
        InputManager.OnTogglePause -= PauseManager.TogglePause;
    }

    protected override void Update()
    {
        base.Update();

        if (_transitionCooldown.IsOnCooldown)
            _transition.color = new Color(
                _transition.color.r,
                _transition.color.g,
                _transition.color.b,
                1f - _transitionCooldown.Progress
            );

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