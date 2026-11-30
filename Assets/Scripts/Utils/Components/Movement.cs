using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : PausableBehaviour
{
    public float Speed { get; set; } = 1f;
    public Vector2 Direction { get; private set; } = Vector2.zero;

    private Rigidbody2D _rigidbody;

    override protected void Awake()
    {
        base.Awake();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    protected override void UnpausedUpdate() =>
        _rigidbody.linearVelocity = Direction * Speed;

    protected override void PausedUpdate() =>
        _rigidbody.linearVelocity = Vector2.zero;

    public void SetDirection(Vector2 direction) =>
        Direction = direction.normalized;

    public void SetDirection(float degress) =>
        SetDirection(new Vector2(
            Mathf.Cos(degress * Mathf.Deg2Rad), 
            Mathf.Sin(degress * Mathf.Deg2Rad))
        );
}