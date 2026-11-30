using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Movement))]
public class Player : PausableBehaviour
{
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Movement _movement;

    protected override void Awake()
    {
        base.Awake();

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _movement = GetComponent<Movement>();

        OnPause += () => _animator.speed = 0f;
        OnUnpause += () => _animator.speed = 1f;
    }

    private void Start()
    {
        _movement.Speed = 5f;
    }

    protected override void UnpausedUpdate()
    {
        _movement.SetDirection(
            InputManager.GetPlayerMovementInput());

        if (_movement.Direction.x != 0)
            _spriteRenderer.flipX = _movement.Direction.x < 0;

        _animator.SetBool("IsMoving", _movement.Direction.sqrMagnitude > 0);
    }
}
