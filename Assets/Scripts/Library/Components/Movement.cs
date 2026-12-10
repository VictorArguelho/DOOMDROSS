using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : PausableBehaviour
{
    private Rigidbody2D _rigidbody;

    private float _speed = 1f;
    private float _speedModifier = 1f;
    [SerializeField] private float _externalVelocityDecayRate = 14f;
    [SerializeField] private float _externalVelocityCounterForce = 8f;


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
    public float ExternalVelocityCounterForce
    {
        get => _externalVelocityCounterForce;
        set => _externalVelocityCounterForce = Mathf.Max(0f, value);
    }

    public Vector2 ExternalVelocity { get; private set; }
    public Vector2 Velocity => Direction * Speed + ExternalVelocity;

    override protected void Awake()
    {
        base.Awake();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    protected override void UnpausedUpdate()
    {
        float decayRate = ExternalVelocityDecayRate;

        if (Vector2.Dot(Direction.Vector, ExternalVelocity) < 0f)
            decayRate += ExternalVelocityCounterForce;

        ExternalVelocity *= Mathf.Exp(-decayRate * Time.deltaTime);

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