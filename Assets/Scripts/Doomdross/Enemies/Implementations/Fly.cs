using UnityEngine;

public class Fly : Enemy
{
    [Header("Fly Properties")]
    [SerializeField] private float _minTimeToChangeDirection;
    [SerializeField] private float _maxTimeToChangeDirection;
    [SerializeField] private float _minForceOnChangeDirection;
    [SerializeField] private float _maxForceOnChangeDirection;

    private Cooldown _changeDirection;

    protected override void Awake()
    {
        base.Awake();

        MoveDirection = GetNewDirection();
        MoveForce = 1f;

        _changeDirection = CreateCooldown(GetChangeDirectionTime());
        _changeDirection.OnCooldownEnd += HandleChangeDirection;
    }

    protected override void StartMove()
    {
        _changeDirection.StartCooldown();
    }

    private void HandleChangeDirection()
    {
        MoveDirection = GetNewDirection();

        _changeDirection.Duration = GetChangeDirectionTime();
        _changeDirection.RestartCooldown();
    }

    private Direction GetNewDirection()
    {
        var randomForce = Random.Range(_minForceOnChangeDirection, _maxForceOnChangeDirection);
        return new(ToPlayerDirection + Direction.Random * randomForce);
    }

    private float GetChangeDirectionTime() =>
        Random.Range(_minTimeToChangeDirection, _maxTimeToChangeDirection);
}