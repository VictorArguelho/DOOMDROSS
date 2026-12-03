using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(AmmoStorage))]
public class Player : PausableBehaviour
{
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Movement _movement;
    private Holder _holder;

    private Weapon _currentWeapon;
    private AmmoStorage _ammoStorage;

    public Weapon CurrentWeapon => _currentWeapon;
    public AmmoStorage AmmoStorage => _ammoStorage;

    protected override void Awake()
    {
        base.Awake();

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _movement = GetComponent<Movement>();
        _holder = GetComponentInChildren<Holder>();

        OnPause += () => _animator.speed = 0f;
        OnUnpause += () => _animator.speed = 1f;

        _ammoStorage = GetComponent<AmmoStorage>();
    }

    private void Start()
    {
        _movement.Speed = 5f;

        InputManager.Instance.OnDropWeapon += () => _holder.TryRelease();
        InputManager.Instance.OnAttack += () => _currentWeapon?.TryAttack();
        InputManager.Instance.OnReload += () => _currentWeapon?.StartReload();

        _ammoStorage.AddAmmo(ProjectileCode.Default, 200);
        _ammoStorage.AddAmmo(ProjectileCode.Shotgun, 10);
        _ammoStorage.AddAmmo(ProjectileCode.Sniper, 20);
        _ammoStorage.AddAmmo(ProjectileCode.RPG, 5);
    }

    protected override void UnpausedUpdate()
    {
        _movement.Direction = InputManager.GetPlayerMovementInput();
        _holder.Direction = InputManager.GetPlayerToMouseDirection(transform.position);

        if (_movement.Direction.Vector.x != 0)
            _spriteRenderer.flipX = _movement.Direction.Vector.x < 0;

        _animator.SetBool("IsMoving", _movement.Direction.Vector.sqrMagnitude > 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Holdable>(out var holdable))
        {
            if (
                _holder.TryHold(holdable) &&
                holdable.TryGetComponent<Weapon>(out var weapon)
            )
            {
                _currentWeapon = weapon;
                if (weapon.TryGetComponent<Gun>(out var gun))
                {
                    gun.AmmoStorage = _ammoStorage;
                }
                _holder.OnRelease += HandleRelease;
            }
        }
    }

    private void HandleRelease(Holder holder, Holdable holdable)
    {
        _currentWeapon = null;
        _holder.OnRelease -= HandleRelease;
    }
}