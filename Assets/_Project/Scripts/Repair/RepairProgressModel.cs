using System;

namespace ContainmentProtocol.Repair
{

public sealed class RepairProgressModel
{
    public RepairProgressModel(float target)
    {
        if (target <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(target));
        }

        Target = target;
    }

    public float Current { get; private set; }
    public float Target { get; }
    public float Normalized => Current / Target;
    public bool IsComplete => Current >= Target;

    public float Add(float amount)
    {
        if (amount < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        float previous = Current;
        Current = Math.Min(Target, Current + amount);
        return Current - previous;
    }
}

}
