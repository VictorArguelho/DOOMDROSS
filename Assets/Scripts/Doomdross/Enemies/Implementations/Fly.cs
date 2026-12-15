using UnityEngine;

public class Fly : Enemy
{
    private Cooldown _changeDirection;

    protected override void Awake()
    {
        base.Awake();

        Movement.Direction = GetNewDirection();

        _changeDirection = CreateCooldown(GetChangeDirectionTime());
        _changeDirection.OnCooldownEnd += HandleChangeDirection;
        _changeDirection.StartCooldown();
    }

    protected override void UnpausedUpdate()
    {
        base.UnpausedUpdate();  
        Renderer.flipX = ToPlayerDirection.Vector.x < 0f;
    }

    private void HandleChangeDirection()
    {
        Movement.Direction = GetNewDirection();
        _changeDirection.Duration = GetChangeDirectionTime();
        _changeDirection.RestartCooldown();
    }

    private float GetChangeDirectionTime() =>
        Random.Range(0.1f, 0.2f);

    private Direction GetNewDirection()
    {
        var randomForce = Random.Range(0.2f, 0.8f);
        return new(ToPlayerDirection + Direction.Random * randomForce);
    }
}