using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(PlayerCombat))]
public class Player : Singleton<Player>
{
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Movement _movement;

    public static bool IsAbleToMove { get; set; } = true;

    public static PlayerCombat Combat { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _movement = GetComponent<Movement>();
        Combat = GetComponent<PlayerCombat>();

        OnPause += () => _animator.speed = 0f;
        OnUnpause += () => _animator.speed = 1f;
    }

    private void Start()
    {
        _movement.Speed = 4f;

        InputManager.OnDropWeapon += () => Combat.TryReleaseWeapon();
        InputManager.OnAttack += () => Combat.TryAttack();
        InputManager.OnReload += () => Combat.Reload();
        InputManager.OnSwitchWeapon += () => Combat.SwitchWeapons();

        Combat.OnRecoil += _movement.AddImpulse;

        Combat.AddAmmo(ProjectileCode.Default, 200);
        Combat.AddAmmo(ProjectileCode.Shotgun, 10);
        Combat.AddAmmo(ProjectileCode.Sniper, 20);
        Combat.AddAmmo(ProjectileCode.RPG, 5);
    }

    protected override void UnpausedUpdate()
    {
        _movement.Direction = IsAbleToMove ? InputManager.GetPlayerMovementInput() : Direction.Zero;
        Combat.SetHoldDirection(InputManager.GetPlayerToMouseDirection());

        if (_movement.Direction.Vector.x != 0)
            _spriteRenderer.flipX = _movement.Direction.Vector.x < 0;

        _animator.SetBool("IsMoving", _movement.Direction.Vector.sqrMagnitude > 0);
    }
}