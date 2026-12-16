using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : PausableBehaviour
{
    private Rigidbody2D _rigidbody;

    private float _speed = 1f;
    private float _speedModifier = 1f;
    private float _externalVelocityDecayRate = 10f;

    public float Speed
    {
        get => _speed;
        set => _speed = Mathf.Max(0f, value);
    }
    public float SpeedModifier
    {
        get => _speedModifier;
        set => _speedModifier = Mathf.Max(0f, value);
    }
    public Direction Direction { get; set; } = Direction.Zero;
    public float ExternalVelocityDecayRate 
    { 
        get => _externalVelocityDecayRate;
        set => _externalVelocityDecayRate = Mathf.Max(0f, value);
    }

    public Vector2 ExternalVelocity { get; private set; }
    public Vector2 Velocity => Direction * Speed + ExternalVelocity;
    public bool Freeze { get; set; } = false;

    override protected void Awake()
    {
        base.Awake();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    protected override void UnpausedUpdate()
    {
        if (Freeze)
        {
            _rigidbody.linearVelocity = Vector2.zero;
            return;
        }

        ExternalVelocity *= Mathf.Exp(-ExternalVelocityDecayRate * Time.deltaTime);

        _rigidbody.linearVelocity = Velocity;
    }

    protected override void PausedUpdate() =>
        _rigidbody.linearVelocity = Vector2.zero;

    public void AddImpulse(Direction direction, float force) =>
        ExternalVelocity += direction.Vector * force;

    public void Reflect(Vector2 normal)
    {
        Direction = new Direction(Vector2.Reflect(Direction.Vector, normal));
        ExternalVelocity = Vector2.Reflect(ExternalVelocity, normal);
    }  
}