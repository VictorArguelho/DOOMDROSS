using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public const float TRANSITION_FADEOUT_TIME = 1f;

    private static readonly Vector2 ROOM_SIZE = new(18f, 10f);
    private static readonly Vector2 ROOM_ENTRY_OFFSET = new(7.5f, 3f);

    [SerializeField] private SpriteRenderer _transition;
    [SerializeField] private GunConfig _defaultGun;
    [SerializeField] private MeleeConfig _defaultMelee;

    private Cooldown _transitionCooldown;

    private bool _startGunPicked;
    private bool _startMeleePicked;
    private bool _startDoorsOpen;

    private void Start()
    {
        InputManager.OnTogglePause += PauseManager.TogglePause;

        MapManager.OnRoomChange += HandleRoomChange;

        _transitionCooldown = CreateCooldown(TRANSITION_FADEOUT_TIME);
        _transitionCooldown.StartCooldown();

        var gun = WeaponSpawner.SpawnGun(_defaultGun, new Vector2(4f, -1.25f));
        var melee = WeaponSpawner.SpawnMelee(_defaultMelee, new Vector2(-4f, -1.25f));

        gun.OnHold += (holder, holdable) => _startGunPicked = true;
        melee.OnHold += (holder, holdable) => _startMeleePicked = true;
    }

    private void OnDestroy()
    {
        InputManager.OnTogglePause -= PauseManager.TogglePause;
    }

    protected override void Update()
    {
        base.Update();

        if (_startGunPicked && _startMeleePicked && !_startDoorsOpen)
        {
            MapManager.OpenDoors();
            _startDoorsOpen = true;
        }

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