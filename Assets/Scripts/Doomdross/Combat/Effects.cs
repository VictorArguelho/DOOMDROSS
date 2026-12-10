using System;
using UnityEngine;

[Serializable]
public struct Effects
{
    [SerializeField] private ProjectileEffectCode[] _projectileEffects;
    [SerializeField] private DefenseEffectData[] _defenseEffects;

    public readonly ProjectileEffectCode[] ProjectileEffects => _projectileEffects;
    public readonly DefenseEffectData[] DefenseEffects => _defenseEffects;

    public Effects(ProjectileEffectCode[] projectileEffects, DefenseEffectData[] defenseEffects)
    {
        _projectileEffects = projectileEffects ?? Array.Empty<ProjectileEffectCode>();
        _defenseEffects = defenseEffects ?? Array.Empty<DefenseEffectData>();
    }
}