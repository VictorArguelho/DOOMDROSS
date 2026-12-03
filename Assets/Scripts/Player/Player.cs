using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Movement))]
public class Player : PausableBehaviour
{
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Movement _movement;
    private Holder _holder;

    protected override void Awake()
    {
        base.Awake();

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _movement = GetComponent<Movement>();
        _holder = GetComponentInChildren<Holder>();

        OnPause += () => _animator.speed = 0f;
        OnUnpause += () => _animator.speed = 1f;
    }

    private void Start()
    {
        _movement.Speed = 5f;
        InputManager.Instance.OnDropGun += () =>
        {
            var a = _holder.TryRelease();
        };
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
            _holder.TryHold(holdable);
    }
}
