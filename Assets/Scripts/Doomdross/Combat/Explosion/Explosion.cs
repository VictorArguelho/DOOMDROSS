using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(SimpleAnimator))]

public class Explosion : PausableBehaviour
{
    private const int EXPLOSION_DAMAGE = 10;
    private const float EXPLOSION_KNOCKBACK_FORCE = 5f;
    private const float FULL_EXPLOSION_TIMER = 0.1f;

    private const float EXPLOSION_SIZE = 2f;
    private const float START_COLLIDER_RADIUS = 0.1f;
    private const float FINAL_COLLIDER_RADIUS = 0.55f;

    private SimpleAnimator _animator;
    private CircleCollider2D _collider;

    private Cooldown _explosionCooldown;
    private Cooldown _fullCooldown;
    private Cooldown _inplosionCooldown;

    private TeamCode _target;
    private Animation _inplosionAnimation;

    private readonly HashSet<GameObject> _hitTargets = new();

    protected override void UnpausedUpdate()
    {
        base.UnpausedUpdate();

        if (_explosionCooldown.IsOnCooldown)
        {
            _collider.radius = Mathf.Lerp(
                START_COLLIDER_RADIUS, 
                FINAL_COLLIDER_RADIUS, 
                _explosionCooldown.Progress
            );
        }

        if (_inplosionCooldown.IsOnCooldown)
        {
            _collider.radius = Mathf.Lerp(
                FINAL_COLLIDER_RADIUS,
                START_COLLIDER_RADIUS,
                _inplosionCooldown.Progress
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(_target.ToString()))
            return;

        if (!_hitTargets.Add(collision.gameObject))
            return;

        if (collision.TryGetComponent<Defense>(out var defense))
            defense.TryTakeDamage(
                EXPLOSION_DAMAGE,
                GetKnockbackDirection(collision.transform.position),
                EXPLOSION_KNOCKBACK_FORCE
            );
    }

    private Direction GetKnockbackDirection(Vector2 targetPosition) =>
        new(targetPosition - (Vector2)transform.position);

    public void Initialize(Animation explosionAnimation, TeamCode target)
    {
        transform.localScale = Vector2.one * EXPLOSION_SIZE;

        GetComponent<SpriteRenderer>().sortingLayerName = "Explosion";
        GetComponent<Rigidbody2D>().gravityScale = 0f;

        _animator = GetComponent<SimpleAnimator>();
        _collider = GetComponent<CircleCollider2D>();

        _collider.radius = START_COLLIDER_RADIUS;
        _collider.isTrigger = true;

        _target = target;
        _inplosionAnimation = new Animation(
            explosionAnimation.Frames.Reverse().ToArray(),
            explosionAnimation.Duration
        );

        _explosionCooldown = CreateCooldown(explosionAnimation.Duration);
        _fullCooldown = CreateCooldown(FULL_EXPLOSION_TIMER);
        _inplosionCooldown = CreateCooldown(_inplosionAnimation.Duration);

        _animator.Play(explosionAnimation);
        _explosionCooldown.OnCooldownEnd += HandleExplosionEnd;
        _explosionCooldown.StartCooldown();
    }

    private void HandleExplosionEnd()
    {
        _explosionCooldown.OnCooldownEnd -= HandleExplosionEnd;

        _fullCooldown.OnCooldownEnd += HandleFullEnd;
        _fullCooldown.StartCooldown();
    }

    private void HandleFullEnd()
    {
        _fullCooldown.OnCooldownEnd -= HandleFullEnd;

        _animator.Play(_inplosionAnimation);
        _inplosionCooldown.OnCooldownEnd += HandleInplosionEnd;
        _inplosionCooldown.StartCooldown();
    }

    private void HandleInplosionEnd()
    {
        _inplosionCooldown.OnCooldownEnd -= HandleInplosionEnd;

        Destroy(gameObject);
    }
}