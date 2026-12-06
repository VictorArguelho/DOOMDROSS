using System;
using UnityEngine;
using UnityEngine.AdaptivePerformance;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Holdable : PausableBehaviour
{
    private Vector2 _beforePauseLinearVelocity;
    private float _beforePauseAngularVelocity;

    public const float LINEAR_DAMPING = 2f;
    public const float ANGULAR_DAMPING = 3f;
    public const float TIME_TOBE_HOLDED = 0.5f;

    protected SpriteRenderer SpriteRenderer { get; private set; }
    protected BoxCollider2D Collider { get; private set; }
    protected Rigidbody2D Rigidbody { get; private set; }
    protected Cooldown HoldCooldown { get; private set; }

    public bool CanBeHeld { get; set; } = true;
    public bool CanBeReleased { get; set; } = true;

    public HoldableConfig Config { get; private set; }
    public Holder Holder { get; private set; }
    public Direction HoldDirection { get; private set; } = Direction.Zero;
    public bool IsHeld => Holder != null;
    public bool CanBeHeldByHolder =>
        CanBeHeld &&
        !IsHeld &&
        !HoldCooldown.IsOnCooldown;

    public event Action<Holder, Holdable> OnHold;
    public event Action<Holder, Holdable> OnRelease;

    protected override void Awake()
    {
        base.Awake();

        SpriteRenderer = GetComponent<SpriteRenderer>();
        Collider = GetComponent<BoxCollider2D>();
        Rigidbody = GetComponent<Rigidbody2D>();

        Rigidbody.linearDamping = LINEAR_DAMPING;
        Rigidbody.angularDamping = ANGULAR_DAMPING;

        HoldCooldown = CreateCooldown(TIME_TOBE_HOLDED);
    }

    protected override void OnPaused()
    {
        _beforePauseLinearVelocity = Rigidbody.linearVelocity;
        _beforePauseAngularVelocity = Rigidbody.angularVelocity;
        Rigidbody.simulated = false;
        Rigidbody.linearVelocity = Vector2.zero;
        Rigidbody.angularVelocity = 0f;
    }

    protected override void OnUnpaused()
    {
        Rigidbody.simulated = true;
        Rigidbody.linearVelocity = _beforePauseLinearVelocity;
        Rigidbody.angularVelocity = _beforePauseAngularVelocity;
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

        if (HoldCooldown.IsOnCooldown)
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

        var holdDistance = 0f;
        if (Config != null)
            holdDistance = Config.HoldDistance;
        transform.localPosition = new Vector2(holdDistance, 0);

        transform.localEulerAngles = Vector3.zero;

        Rigidbody.bodyType = RigidbodyType2D.Kinematic;
        Rigidbody.linearVelocity = Vector2.zero;
        Rigidbody.angularVelocity = 0f;

        Collider.enabled = false;

        OnHold?.Invoke(holder, this);
    }

    protected virtual void Release()
    {
        var holder = Holder;
        Holder = null;

        transform.SetParent(null);
        Rigidbody.bodyType = RigidbodyType2D.Dynamic;

        var releaseForce = 0f;
        if (Config != null)
            releaseForce = Config.ReleaseForce;

        var spinForce = 0f;
        if (Config != null)
            spinForce = Config.SpinForce;

        Rigidbody.AddForce(HoldDirection * releaseForce, ForceMode2D.Impulse);
        Rigidbody.angularVelocity = spinForce;

        Collider.enabled = true;

        HoldCooldown.RestartCooldown();
        OnRelease?.Invoke(holder, this);
    }
}