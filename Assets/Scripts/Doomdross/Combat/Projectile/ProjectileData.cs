using System;
using System.Linq;
using UnityEngine;

public readonly struct ProjectileData
{
    //Identification
    public readonly ProjectileConfigData Config { get; }
    public readonly TeamCode Target { get; }

    //Projectile
    public readonly Direction Direction { get; }
    public readonly float Speed { get; }
    public readonly float Damage { get; }

    //Effects
    public readonly Effects[] Effects { get; }
    public readonly GameObject[] NoCollideObjects { get; }

    public ProjectileData(
        ProjectileConfigData config,
        TeamCode target,

        Direction direction,
        float speed,
        float damage,

        Effects[] modifiers,
        GameObject[] noCollideObjects = null
    )
    {
        Config = config;
        Target = target;

        Direction = direction;
        Speed = speed;
        Damage = damage;

        Effects = (config.Effects ?? Array.Empty<Effects>())
            .Concat(modifiers ?? Array.Empty<Effects>())
            .ToArray();
        NoCollideObjects = noCollideObjects ?? Array.Empty<GameObject>();
    }
}