using UnityEngine;

[RequireComponent(typeof(SimpleAnimator))]
public class Worm : Enemy
{
    [Header("Worm Properties")]
    [SerializeField] private Animation _moveAnimation;
    [SerializeField] private float _timeToMove;

    private SimpleAnimator _animator;
    private Cooldown _toMoveCooldown;
    private Cooldown _onMoveCooldown;

    protected override void Awake()
    {
        base.Awake();

        _animator = GetComponent<SimpleAnimator>();

        MoveForce = 0f;

        _toMoveCooldown = CreateCooldown(_timeToMove);
        _onMoveCooldown = CreateCooldown(_moveAnimation.Duration);

        _toMoveCooldown.OnCooldownEnd += _onMoveCooldown.StartCooldown;
        _onMoveCooldown.OnCooldownEnd += _toMoveCooldown.StartCooldown;
        _onMoveCooldown.OnCooldownStart += () => _animator.Play(_moveAnimation);
    }

    protected override void StartMove()
    {
        _onMoveCooldown.StartCooldown();
    }

    protected override void UnpausedUpdate()
    {
        if (_onMoveCooldown.IsOnCooldown)
            MoveForce = Mathf.Clamp01(_onMoveCooldown.Progress * 2f);

        if (_toMoveCooldown.IsOnCooldown)
            MoveForce = Mathf.Clamp01(1f - _toMoveCooldown.Progress * 2f);

        MoveDirection = ToPlayerDirection;

        base.UnpausedUpdate();
    }
}