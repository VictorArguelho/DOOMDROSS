using System;
using UnityEngine;

public readonly struct ProjectileData
{
    public readonly Modifiers[] Modifiers { get; }
    public readonly ProjectileCode Code { get; }
    public readonly TeamCode Target { get; }
    public readonly EffectCode[] Effects { get; }
    public readonly Sprite Sprite { get; }
    public readonly Vector2 Hitbox { get; }
    public readonly float Size { get; }
    public readonly Direction Direction { get; }
    public readonly int Speed { get; }
    public readonly float Damage { get; }
    public readonly GameObject[] NoCollideObjects { get; }

    public ProjectileData(
        ProjectileConfig config,
        Modifiers[] modifiers,
        int speed,
        Direction direction,
        TeamCode target,
        float damage,
        GameObject[] noCollideObjects = null
    )
    {
        Modifiers = modifiers ?? Array.Empty<Modifiers>();
        Code = config.Code;
        Target = target;
        Effects = config.Effects ?? Array.Empty<EffectCode>();
        Sprite = config.Sprite;
        Hitbox = config.Hitbox;
        Size = config.Size;
        Direction = direction;
        Speed = speed;
        Damage = damage;
        NoCollideObjects = noCollideObjects ?? Array.Empty<GameObject>();
    }

    public ProjectileData(
        Modifiers[] modifiers,
        ProjectileCode code,
        TeamCode target,
        EffectCode[] effects,
        Sprite sprite,
        Vector2 hitbox,
        float size,
        Direction direction,
        int speed,
        float damage,
        GameObject[] noCollideObjects = null
    )
    {
        Modifiers = modifiers ?? Array.Empty<Modifiers>();
        Code = code;
        Target = target;
        Effects = effects ?? Array.Empty<EffectCode>();
        Sprite = sprite;
        Hitbox = hitbox;
        Size = size;
        Direction = direction;
        Speed = speed;
        Damage = damage;
        NoCollideObjects = noCollideObjects ?? Array.Empty<GameObject>();
    }
}