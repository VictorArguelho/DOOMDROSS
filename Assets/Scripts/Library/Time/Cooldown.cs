using System;
using UnityEngine;

public class Cooldown : PausableBehaviour
{
    private Timer _timer;
    private bool _hasBeenStarted;
    private bool _endEventInvoked = true;
    private float _duration;
    private float _elapsed;

    public float Duration
    {
        get => _duration;
        set => _duration = Mathf.Max(0f, value);
    }

    public TimeType TimeType { get; set; } = TimeType.None;
    public bool Loop { get; set; }

    public float Elapsed
    {
        get => _elapsed;
        private set => _elapsed = Mathf.Clamp(value, 0f, Duration);
    }

    public bool IsRunning { get; private set; }
    public bool IsOnCooldown => IsRunning && Elapsed < Duration;
    public bool IsReady => !IsOnCooldown;
    public float Remaining => Mathf.Max(0f, Duration - Elapsed);
    public float Progress => _hasBeenStarted ? (Duration > 0f ? Mathf.Clamp01(Elapsed / Duration) : 1f) : 1f;

    public event Action OnCooldownStart;
    public event Action OnCooldownEnd;

    protected override void Awake()
    {
        base.Awake();
        _timer = CreateTimer();
    }

    protected override void UnpausedUpdate()
    {
        if (!IsRunning)
            return;

        switch (TimeType)
        {
            case TimeType.Unpaused:
                Elapsed = _timer.UnpausedElapsed;
                break;

            case TimeType.Paused:
                Elapsed = _timer.PausedElapsed;
                break;

            case TimeType.Both:
                Elapsed = _timer.TotalElapsed;
                break;

            default:
                return;
        }

        if (IsOnCooldown || _endEventInvoked)
            return;

        _endEventInvoked = true;

        if (Loop)
            RestartCooldown();
        else
        {
            IsRunning = false;
            _timer.StopTimer();
        }

        OnCooldownEnd?.Invoke();
    }

    public void StartCooldown()
    {
        if (IsRunning)
            return;

        RestartCooldown();
    }

    public void RestartCooldown()
    {
        _hasBeenStarted = true;
        IsRunning = true;
        _timer.Restart();

        Elapsed = 0f;
        _endEventInvoked = false;

        OnCooldownStart?.Invoke();
    }

    public void StopCooldown()
    {
        IsRunning = false;
        _timer.StopTimer();
    }

    public void ClearOnCooldownEndInscriptions()
    {
        OnCooldownEnd = null;
    }
}