using System;
using UnityEngine;

public abstract class PausableBehaviour : MonoBehaviour
{
    public bool IsPaused { get; private set; }
    public event Action OnPause;
    public event Action OnUnpause;

    protected virtual void Awake()
    {
        IsPaused = PauseManager.IsPaused;
        PauseManager.RegisterPausable(this);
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

    public void TogglePause()
    {
        if (IsPaused)
            Unpause();
        else
            Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        OnPause?.Invoke();
    }

    public void Unpause()
    {
        IsPaused = false;
        OnUnpause?.Invoke();
    }
}