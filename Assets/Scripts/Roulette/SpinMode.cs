using System;
using System.Collections;

public enum SpinState
{
    Rotating,
    Stopping,
    Stopped
}

public abstract class SpinMode
{
    public RouletteLight RouletteLight;

    public const int MaxCell = 6;

    public SpinState state { get; protected set; } = SpinState.Stopped;
    public bool isFatal { get; protected set; } = false;
    public RouletteRandom Random => Game.Instance.Random;
    public int MaxCells => Game.MaxCells;
    public int FatalCells => Game.Instance.FatalCells;

    public virtual float DefaultRotationTime => 0.1f;
    public virtual float DelayRotationTime => 0.6f;

    public event Action RouletteFinished;

    protected float rotationTime = 0.1f;

    public SpinMode(RouletteLight light)
    {
        RouletteLight = light;
    }

    protected void Finish()
    {
        RouletteFinished?.Invoke();
    }

    public abstract void Start();
    public abstract void Stop();
    public abstract IEnumerator Rotate();
    protected abstract void SetFatalCellLight(int index);
    protected abstract void SetSaveCellLight(int index);
}