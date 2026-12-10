using System;
using System.Linq;
using UnityEngine;

public static class ProjectileSpawner
{
    private static GameObject _projectilePrefab;

    private static GameObject ProjectilePrefab => _projectilePrefab ??= Resources.Load<GameObject>("Prefabs/Projectile");

    public static Projectile SpawnProjectile(ProjectileData data, Vector2 position) =>
        InstantiateProjectile(position).Initialize(data);

    public static Projectile SpawnProjectile(
        ProjectileData data, 
        Vector2 position, 
        Modifiers[] modifiers
    ) =>
        InstantiateProjectile(position)
        .Initialize(GetProjectileData(data, modifiers));

    private static Projectile InstantiateProjectile(Vector2 position) =>
        UnityEngine.Object.Instantiate(
            ProjectilePrefab,
            position,
            Quaternion.identity
        ).GetComponent<Projectile>();

    private static ProjectileData GetProjectileData(ProjectileData data, Modifiers[] modifiers)
    {
        return new(
            data.Config,
            data.Target,
            data.Direction,
            data.Speed,
            data.Damage,
            data.Effects.Concat(
                (modifiers ?? Array.Empty<Modifiers>())
                    .SelectMany(m => m.Effects ?? Array.Empty<Effects>())
            ).ToArray(),
            data.NoCollideObjects
        );
    }
}