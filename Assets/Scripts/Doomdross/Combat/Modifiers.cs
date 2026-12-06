using System;
using UnityEngine;

[Serializable]
public class Modifiers
{
    [SerializeField] private EffectCode[] _effects;

    public EffectCode[] Effects => _effects;

    public Modifiers(EffectCode[] effects)
    {
        _effects = effects ?? Array.Empty<EffectCode>();
    }
}