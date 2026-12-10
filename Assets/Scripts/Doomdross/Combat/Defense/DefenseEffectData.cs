using System;
using UnityEngine;

[Serializable]
public struct DefenseEffectData
{
    [Header("General")]
    [SerializeField] private DefenseEffectCode _effectCode;
    [SerializeField] private float _tickInterval;
    [SerializeField] private int _tickCount;
    [SerializeField] private Sprite _icon;

    [Header("DamageEffect")]
    [SerializeField] private bool _dealDamage;
    [SerializeField] private int _minDamage;
    [SerializeField] private int _maxDamage;

    [Header("Others")]
    [SerializeField] private float _speedRatio;

    public readonly DefenseEffectCode EffectCode => _effectCode;
    public readonly float TickInterval => _tickInterval;
    public readonly int TickCount => _tickCount;
    public readonly Sprite Icon => _icon;

    public readonly bool DealDamage => _dealDamage;
    public readonly int MinDamage => _minDamage;
    public readonly int MaxDamage => _maxDamage;

    public readonly float SpeedRatio => _speedRatio;
}