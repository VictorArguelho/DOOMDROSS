using System;
using UnityEngine;

public abstract class PausableBehaviour : MonoBehaviour
{
    public bool IsControledByManager { get; private set; } = false;
    public bool IsPaused { get; private set; }
    public event Action OnPause;
    public event Action OnUnpause;

    protected virtual void Awake()
    {
        IsPaused = PauseManager.IsPaused;
        SetControlledByManager(true);
    }

    protected virtual void Update()
    {
        if (IsPaused)
            PausedUpdate();
        else
            UnpausedUpdate();
    }

    protected virtual void UnpausedUpdate() { }
    protected virtual void PausedUpdate() { }
    protected virtual void OnPaused() { }
    protected virtual void OnUnpaused() { }

    public void SetControlledByManager(bool controlled)
    {
        if (controlled == IsControledByManager)
            return;

        IsControledByManager = controlled;

        if (controlled)
            PauseManager.RegisterPausable(this);
        else
            PauseManager.UnregisterPausable(this);
    }

    public void TogglePause()
    {
        if (IsPaused)
            Unpause();
        else
            Pause();
    }

    public void Pause()
    {
        if (IsPaused)
            return;

        IsPaused = true;
        OnPaused();
        OnPause?.Invoke();
    }

    public void Unpause()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        OnUnpaused();
        OnUnpause?.Invoke();
    }

    protected Timer CreateTimer() =>
        gameObject.AddComponent<Timer>();

    protected Cooldown CreateCooldown()
    {
        var cooldown = gameObject.AddComponent<Cooldown>();
        cooldown.SetControlledByManager(false);
        cooldown.Unpause();
        return cooldown;
    }
        

    protected Cooldown CreateCooldown(
        float duration,
        TimeType timeType = TimeType.Unpaused,
        bool loop = false
    )
    {
        var cooldown = CreateCooldown();
        cooldown.Duration = duration;
        cooldown.TimeType = timeType;
        cooldown.Loop = loop;
        return cooldown;
    }
}