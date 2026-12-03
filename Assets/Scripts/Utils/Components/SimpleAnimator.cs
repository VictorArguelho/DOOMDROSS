using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SimpleAnimator : PausableBehaviour
{
    private SpriteRenderer _target;
    private Cooldown _frameDuration;

    private Animation _currentAnim;
    private int _concluedFrames;
    private bool _inAnimation = false;

    public bool Loop { get; set; } = false;

    public event Action OnAnimationEnd;

    protected override void Awake()
    {
        base.Awake();

        _target = GetComponent<SpriteRenderer>();
        _frameDuration = CreateCooldown(0f, TimeType.Both, true);
        _frameDuration.OnCooldownEnd += NextFrame;
    }

    public void Play(Animation anim)
    {
        if (_inAnimation)
            return;

        ForcePlay(anim);
    }

    public void ForcePlay(Animation anim)
    {
        if (anim.Frames == null || anim.Frames.Length == 0)
            return;

        if (anim.Duration <= 0f)
            return;

        _inAnimation = true;
        _currentAnim = anim;
        _concluedFrames = 0;
        _frameDuration.Duration = anim.Duration / anim.Frames.Length;
        _frameDuration.RestartCooldown();
        SetSprite(0);
    }

    public void NextFrame()
    {
        if (!_inAnimation)
            return;

        _concluedFrames++;

        if (_concluedFrames >= _currentAnim.Frames.Length)
        {
            EndAnimation();
            return;
        }

        SetSprite(_concluedFrames);
    }

    public void EndAnimation()
    {
        _inAnimation = false;
        _frameDuration.StopCooldown();
        if (Loop)
            ForcePlay(_currentAnim);
        else
            _currentAnim = default;

        OnAnimationEnd?.Invoke();
    }

    private void SetSprite(int sprite) =>
        _target.sprite = _currentAnim.Frames[sprite];
}