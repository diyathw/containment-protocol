using System;

namespace ContainmentProtocol.Core
{

public sealed class CountdownModel
{
    public CountdownModel(float durationSeconds)
    {
        if (durationSeconds <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(durationSeconds));
        }

        RemainingSeconds = durationSeconds;
    }

    public float RemainingSeconds { get; private set; }
    public bool HasExpired => RemainingSeconds <= 0f;

    public bool Tick(float deltaSeconds)
    {
        if (deltaSeconds < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
        }

        if (HasExpired)
        {
            return false;
        }

        RemainingSeconds = Math.Max(0f, RemainingSeconds - deltaSeconds);
        return HasExpired;
    }
}

}
