using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Holdable : PausableBehaviour
{
    public const float LINEAR_DAMPING = 2f;

    protected SpriteRenderer SpriteRenderer { get; private set; }
    protected BoxCollider2D Collider { get; private set; }
    protected Rigidbody2D Rigidbody { get; private set; }

    public bool CanBeHeld { get; set; } = true;
    public bool CanBeReleased { get; set; } = true;

    public HoldableConfig Config { get; private set; }
    public Holder Holder { get; private set; }
    public Direction HoldDirection { get; private set; } = Direction.Zero;
    public bool IsHeld => Holder != null;

    protected override void Awake()
    {
        base.Awake();

        SpriteRenderer = GetComponent<SpriteRenderer>();
        Collider = GetComponent<BoxCollider2D>();
        Rigidbody = GetComponent<Rigidbody2D>();

        Rigidbody.linearDamping = LINEAR_DAMPING;
    }

    public void SetConfig(HoldableConfig config)
    {
        if (Collider == null)
            Collider = GetComponent<BoxCollider2D>();

        Config = config;
        transform.localScale = Vector3.one * Config.Size;
        Collider.size = Config.HitboxSize;
    }

    public void SetHoldDirection(Direction direction)
    {
        HoldDirection = direction;
        SpriteRenderer.flipY =
            HoldDirection.Degrees > 90 && HoldDirection.Degrees < 180
            || HoldDirection.Degrees > -180 && HoldDirection.Degrees < -90;
    }

    public bool TryHold(Holder holder)
    {
        if (IsHeld)
            return false;

        if (!CanBeHeld)
            return false;

        Hold(holder);
        return true;
    }

    public bool TryRelease()
    {
        if (!IsHeld)
            return false;

        if (!CanBeReleased)
            return false;

        Release();
        return true;
    }

    protected virtual void Hold(Holder holder)
    {
        Holder = holder;

        transform.SetParent(holder.transform);
        transform.eulerAngles = Vector3.zero;
        Rigidbody.bodyType = RigidbodyType2D.Kinematic;

        var holdDistance = 0f;
        if (Config != null)
            holdDistance = Config.HoldDistance;
        transform.localPosition = new Vector2(holdDistance, 0);
    }

    protected virtual void Release()
    {
        Holder = null;

        transform.SetParent(null);
        Rigidbody.bodyType = RigidbodyType2D.Dynamic;

        var releaseForce = 0f;
        if (Config != null)
            releaseForce = Config.ReleaseForce;

        Rigidbody.AddForce(HoldDirection * releaseForce, ForceMode2D.Impulse);
    }
}