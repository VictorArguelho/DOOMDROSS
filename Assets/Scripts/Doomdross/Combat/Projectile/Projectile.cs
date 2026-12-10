using System.Linq;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Movement))]
public class Projectile : PausableBehaviour
{
    private SpriteRenderer _renderer;
    private BoxCollider2D _collider;
    private Movement _movement;

    private ProjectileData _data;
    private IProjectileEffect[] _effects;

    private bool _hasBeenCollided = false;
    private bool _preventDestruction = false;

    private GameObject _lastCollideObject = null;


    protected override void Awake()
    {
        base.Awake();

        _renderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<BoxCollider2D>();
        _movement = GetComponent<Movement>();
    }

    public Projectile Initialize(ProjectileData data)
    {
        _data = data;

        _renderer.sprite = data.Config.Sprite;

        _movement.Direction = data.Direction;
        _movement.Speed = data.Speed;

        _collider.size = data.Config.Hitbox;
        transform.localScale = Vector2.one * data.Config.Size;
        transform.rotation = Quaternion.Euler(0, 0, data.Direction.Degrees);

        _effects = data.Effects
            .SelectMany(m => m.ProjectileEffects)
            .Distinct()
            .Select(ProjectileEffectFactory.Create)
            .Where(e => e != null)
            .ToArray();

        return this;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (
            _hasBeenCollided || 
            _data.NoCollideObjects.Contains(collision.gameObject) || 
            collision.gameObject == _lastCollideObject
        )
            return;

        if (collision.CompareTag("Environment"))
            HandleCollision(collision, true);
        else if (collision.CompareTag(_data.Target.ToString()))
        {
            HandleTargetCollision(collision.gameObject);
            HandleCollision(collision, false);
        }
    }

    private void HandleCollision(Collider2D collision, bool isEnvironment)
    {
        _hasBeenCollided = true;
        _preventDestruction = false;
        _lastCollideObject = collision.gameObject;

        foreach (var effect in _effects)
        {
            if (isEnvironment)
                effect.OnEnvironmentCollision(this, collision);
            else
                effect.OnTargetCollision(this, collision);
        }

        if (!_preventDestruction)
            Destroy(gameObject);
        else
            _hasBeenCollided = false;
    }

    private void HandleTargetCollision(GameObject gameObject)
    {
        if (gameObject.TryGetComponent<Defense>(out var defense))
        {
            defense.TryTakeDamage(
                Mathf.RoundToInt(_data.Damage),
                _data.Direction,
                _data.Config.Knockback,
                _data.Effects
                    .SelectMany(e => e.DefenseEffects)
                    .GroupBy(e => e.EffectCode)
                    .Select(g => g.First())
                    .ToArray(),
                out var wasApplied
            );
        }
    }

    public void PreventDestruction() =>
        _preventDestruction = true;

    public ProjectileData GetData() =>
        _data;

    public void Reflect(Vector2 normal) =>
        _movement.Reflect(normal);
}