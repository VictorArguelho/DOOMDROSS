using System;

public static class PauseManager
{
    public static bool IsPaused { get; private set; }
    public static event Action OnPause;
    public static event Action OnUnpause;

    public static void RegisterPausable(PausableBehaviour pausable)
    {
        OnPause += pausable.Pause;
        OnUnpause += pausable.Unpause;
    }

    public static void UnregisterPausable(PausableBehaviour pausable)
    {
        OnPause -= pausable.Pause;
        OnUnpause -= pausable.Unpause;
    }

    public static void TogglePause()
    {
        if (IsPaused)
            Unpause();
        else
            Pause();
    }

    public static void Pause()
    {
        if (IsPaused)
            return;

        IsPaused = true;
        OnPause?.Invoke();
    }

    public static void Unpause()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        OnUnpause?.Invoke();
    }
}