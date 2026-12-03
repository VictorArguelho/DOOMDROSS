using System.Linq;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Movement))]
public class Projectile : PausableBehaviour
{
    private const float DIVISION_SPEED_RATIO = 0.5f;
    private const float DIVISION_DAMAGE_RATIO = 0.5f;
    private const float DIVISION_SIZE_RATIO = 0.7f;
    private const int DIVISION_PROJECTILE_COUNT = 2;
    private const float DIVISION_MIN_ANGLE = 40f;

    private const float RICOCHET_MIN_SPEED_RATIO = 0.5f;

    private Movement _movement;
    private ProjectileData _data;

    private int _ricochetMinSpeed;
    private int _ricochets;

    private bool _hasBeenCollided = false;

    public void Initialize(ProjectileData data)
    {
        _data = data;
        _movement = GetComponent<Movement>();

        GetComponent<SpriteRenderer>().sprite = data.Sprite;

        _movement.Direction = data.Direction;
        _movement.Speed = data.Speed;

        transform.localScale = Vector2.one * data.Size;
        transform.rotation = Quaternion.Euler(0, 0, data.Direction.Degrees);
        GetComponent<BoxCollider2D>().size = data.Hitbox * data.Size;

        _ricochetMinSpeed = Mathf.FloorToInt(RICOCHET_MIN_SPEED_RATIO * data.Speed);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_hasBeenCollided || _data.NoCollideObjects.Contains(collision.gameObject))
            return;

        if (collision.CompareTag("Environment"))
        {
            _hasBeenCollided = true;

            var destroy = true;

            if (HasEffect(EffectCode.Division))
                Division(collision);
            if (HasEffect(EffectCode.Ricochet))
            {
                Ricochet(collision);
                destroy = false;
            }

            if (destroy)
                Destroy(gameObject, 0.01f);
        }

        if (collision.CompareTag(_data.Target.ToString()))
        {
            _hasBeenCollided = true;

            //implementar dano

            if (HasEffect(EffectCode.Division))
                Division(collision);
            Destroy(gameObject, 0.01f);
        }
    }

    private bool HasEffect(EffectCode effect) =>
        _data.Effects.Contains(effect) ||
        _data.Modifiers.Any(m => m.Effects.Contains(effect));

    private void Division(Collider2D collision)
    {
        Vector2 normal = Utils.GetCollisionNormal(collision, transform);

        for (int i = 0; i < DIVISION_PROJECTILE_COUNT; i++)
        {
            float minDot = Mathf.Cos(DIVISION_MIN_ANGLE * Mathf.Deg2Rad);
            Vector2 direction;
            do
                direction = Random.insideUnitCircle.normalized;
            while (Vector2.Dot(direction, normal) <= minDot);

            ProjectilesSpawner.SpawnProjectile(
                new(
                    _data.Modifiers
                        .Select(m => m = new(
                            m.Effects
                            .Where(e => e != EffectCode.Division)
                            .ToArray()
                        ))
                        .ToArray(),
                    _data.Code,
                    _data.Target,
                    _data.Effects
                        .Where(e => e != EffectCode.Division)
                        .ToArray(),
                    _data.Sprite,
                    _data.Hitbox,
                    _data.Size * DIVISION_SIZE_RATIO,
                    new(direction),
                    Mathf.FloorToInt(_data.Speed * DIVISION_SPEED_RATIO),
                    _data.Damage * DIVISION_DAMAGE_RATIO,
                    new GameObject[1] { collision.gameObject }
                ),
                (Vector2)transform.position + normal * 0.05f
            );
        }
    }

    private void Ricochet(Collider2D collision)
    {
        _hasBeenCollided = false;
        _ricochets++;

        if (_ricochets >= _data.Speed - _ricochetMinSpeed)
            Destroy(gameObject, 0.01f);

        _movement.Direction = new(Vector2.Reflect(
            _movement.Direction,
            Utils.GetCollisionNormal(collision, transform)
        ));
        _movement.Speed = _data.Speed - _ricochets;
    }
}