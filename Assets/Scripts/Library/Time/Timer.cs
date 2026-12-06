using UnityEngine;

public class Timer : PausableBehaviour
{
    public bool IsRunning { get; private set; } = false;
    public float UnpausedElapsed { get; private set; }
    public float PausedElapsed { get; private set; }
    public float TotalElapsed => UnpausedElapsed + PausedElapsed;

    protected override void UnpausedUpdate()
    {
        if (IsRunning)
            UnpausedElapsed += Time.deltaTime;
    }
        

    protected override void PausedUpdate()
    {
        if (IsRunning)
            PausedElapsed += Time.unscaledDeltaTime;
    }

    public void StartTimer() =>
        IsRunning = true;

    public void StopTimer() =>
        IsRunning = false;

    public void ResetTimer()
    {
        UnpausedElapsed = 0f;
        PausedElapsed = 0f;
    }

    public void Restart()
    {
        ResetTimer();
        StartTimer();
    }
}