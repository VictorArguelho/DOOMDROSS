using System;
using UnityEngine;

[Serializable]
public struct Animation
{
    [SerializeField] private Sprite[] _frames;
    [SerializeField] private float _duration;

    public readonly Sprite[] Frames => _frames;
    public readonly float Duration => _duration;

    public Animation(Sprite[] frames, float duration)
    {
        _frames = frames;
        _duration = duration;
    }
}