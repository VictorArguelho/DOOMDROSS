using System;
using UnityEngine;

public class ActivateAnimation
{
    private readonly SpriteRenderer _target;
    private readonly float _frameTime;
    private readonly Sprite[] _animation;

    private bool _hasBeenActivated = false;
    private float _timeSinceActivation = 0f;

    public ActivateAnimation(
        SpriteRenderer target,
        Sprite firstSprite,
        Sprite[] animation,
        float animationDuration
    )
    {
        _target = target;
        _target.sprite = firstSprite;
        _animation = animation;
        _frameTime = animationDuration / _animation.Length;
    }

    public void Update()
    {
        if (!_hasBeenActivated)
            return;
        _timeSinceActivation += Time.deltaTime;
        _target.sprite = _animation[GetCurrentFrame()];
    }

    public void Activate()
    {
        _hasBeenActivated = true;
        _timeSinceActivation = 0;
    }

    private int GetCurrentFrame()
    {
        var frame = (int)MathF.Floor(_timeSinceActivation / _frameTime);
        return Mathf.Min(frame, _animation.Length - 1);
    }
}