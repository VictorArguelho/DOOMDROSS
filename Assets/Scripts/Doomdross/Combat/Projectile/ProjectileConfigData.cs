using System;
using UnityEngine;

[Serializable]
public struct ProjectileConfigData
{
    [Header("Identifier")]
    [SerializeField] private ProjectileCode _code;

    [Header("Object")]
    [SerializeField] private Sprite _sprite;
    [SerializeField] private float _size;
    [SerializeField] private Vector2 _hitbox;

    [Header("Effects")]
    [SerializeField] private float _knockBack;
    [SerializeField] private Effects[] _effects;

    public readonly ProjectileCode Code => _code;

    public readonly Sprite Sprite => _sprite;
    public readonly float Size => _size;
    public readonly Vector2 Hitbox => _hitbox;

    public readonly float Knockback => _knockBack;
    public readonly Effects[] Effects => _effects;

    public ProjectileConfigData(
        ProjectileCode code,

        Sprite sprite,
        Vector2 hitbox,
        float size,

        float knockback,
        Effects[] modifiers = null
    )
    {
        _code = code;

        _sprite = sprite;
        _hitbox = hitbox;
        _size = size;

        _knockBack = knockback;
        _effects = modifiers ?? Array.Empty<Effects>();
    }
}