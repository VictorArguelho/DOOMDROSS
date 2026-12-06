using UnityEngine;

public static class ProjectilesSpawner
{
    private static GameObject _projectilePrefab;

    private static GameObject ProjectilePrefab => _projectilePrefab ??= Resources.Load<GameObject>("Prefabs/Projectile");

    public static Projectile SpawnProjectile(ProjectileData data, Vector2 position)
    {
        var projectile = Object.Instantiate(
            ProjectilePrefab,
            position,
            Quaternion.identity
        ).GetComponent<Projectile>();

        projectile.Initialize(data);

        return projectile;
    }

    public static Projectile SpawnProjectile(
        ProjectileConfig config,
        Modifiers[] modifiers,
        Vector2 position,
        Direction direction,
        int speed,
        TeamCode target,
        float damage
    )
    {
        var projectile = Object.Instantiate(
            ProjectilePrefab,
            position,
            Quaternion.identity
        ).GetComponent<Projectile>();

        projectile.Initialize(new(
            config,
            modifiers,
            speed,
            direction,
            target,
            damage
        ));

        return projectile;
    }
}