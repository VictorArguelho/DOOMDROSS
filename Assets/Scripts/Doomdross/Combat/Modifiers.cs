using System;
using UnityEngine;

[Serializable]
public struct Modifiers
{
    [SerializeField] private Effects[] _effects;

    public readonly Effects[] Effects => _effects;

    public Modifiers(Effects[] effects)
    {
        _effects = effects;
    }
}