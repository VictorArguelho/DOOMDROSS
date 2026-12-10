using System.Linq;
using UnityEngine;

public class DivisionEffect : IProjectileEffect
{
    private const int DIVISION_PROJECTILE_COUNT = 2;
    private const float DIVISION_MIN_ANGLE = 60f;

    private const float DIVISION_SIZE_RATIO = 0.7f;
    private const float DIVISION_SPEED_RATIO = 0.5f;
    private const float DIVISION_DAMAGE_RATIO = 0.5f;

    public void OnEnvironmentCollision(Projectile projectile, Collider2D collision) =>
        Divide(projectile, collision);

    public void OnTargetCollision(Projectile projectile, Collider2D collision) =>
        Divide(projectile, collision);

    private void Divide(Projectile projectile, Collider2D collision)
    {
        Vector2 normal = Utils.GetCollisionNormal(collision, projectile.transform);

        for (int i = 0; i < DIVISION_PROJECTILE_COUNT; i++)
        {
            SpawnProjectile(
                projectile.transform.position,
                projectile.GetData(), 
                GetDirection(normal),
                collision.gameObject
            );
        }
    }

    private Direction GetDirection(Vector2 normal)
    {
        float minDot = Mathf.Cos(DIVISION_MIN_ANGLE * Mathf.Deg2Rad);
        Vector2 direction;

        do
            direction = Random.insideUnitCircle.normalized;
        while (Vector2.Dot(direction, normal) <= minDot);

        return new(direction);
    }

    private void SpawnProjectile(
        Vector2 position,
        ProjectileData data, 
        Direction direction,
        GameObject noCollideObject
    ) =>
        ProjectileSpawner.SpawnProjectile(
            GetSpawnData(data, direction, noCollideObject),
            position + direction.Vector * 0.1f
        );

    private ProjectileData GetSpawnData(
        ProjectileData data, 
        Direction direction, 
        GameObject noCollideObject
    ) =>
        new(
            GetConfigData(data.Config),
            data.Target,

            direction,
            data.Speed * DIVISION_SPEED_RATIO,
            data.Damage * DIVISION_DAMAGE_RATIO,

            GetModifiersWithoutDivision(data.Effects),
            data.NoCollideObjects.Append(noCollideObject).ToArray()
        );

    private ProjectileConfigData GetConfigData(ProjectileConfigData config) =>
        new(
            config.Code,

            config.Sprite,
            config.Hitbox,
            config.Size * DIVISION_SIZE_RATIO,

            config.Knockback,
            GetModifiersWithoutDivision(config.Effects)
        );

    private static Effects[] GetModifiersWithoutDivision(Effects[] modifiers) =>
        modifiers
            .Select(m => new Effects(
                m.ProjectileEffects
                    .Where(e => e != ProjectileEffectCode.Division)
                    .ToArray(),
                m.DefenseEffects
            ))
            .ToArray();
}