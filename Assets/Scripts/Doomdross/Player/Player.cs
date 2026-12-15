using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(PlayerCombat))]
[RequireComponent(typeof(Defense))]
[RequireComponent(typeof(DamageFlash))]
public class Player : Singleton<Player>
{
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;

    public static bool IsAbleToMove { get; set; } = true;

    public static Movement Movement { get; private set; }
    public static PlayerCombat Combat { get; private set; }
    public static Defense Defense { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();

        Movement = GetComponent<Movement>();
        Combat = GetComponent<PlayerCombat>();
        Defense = GetComponent<Defense>();

        OnPause += () => _animator.speed = 0f;
        OnUnpause += () => _animator.speed = 1f;
    }

    private void Start()
    {
        Movement.Speed = 4f;

        Defense.MaxLife = 100;
        Defense.HealAllLife();
        Defense.IvulnerabilityTime = 1f;

        InputManager.OnDropWeapon += () => Combat.TryReleaseWeapon();
        InputManager.OnAttack += () => Combat.TryAttack();
        InputManager.OnReload += () => Combat.Reload();
        InputManager.OnSwitchWeapon += () => Combat.SwitchWeapons();

        Combat.OnRecoil += Movement.AddImpulse;
    }

    protected override void UnpausedUpdate()
    {
        Movement.Direction = IsAbleToMove ? InputManager.GetPlayerMovementInput() : Direction.Zero;
        Combat.SetHoldDirection(InputManager.GetPlayerToMouseDirection());

        if (Movement.Direction.Vector.x != 0)
            _spriteRenderer.flipX = Movement.Direction.Vector.x < 0;

        _animator.SetBool("IsMoving", Movement.Direction.Vector.sqrMagnitude > 0);
    }
}