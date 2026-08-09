using ContainmentProtocol.Core;
using NUnit.Framework;

namespace ContainmentProtocol.Tests
{

public sealed class CountdownModelTests
{
    [Test]
    public void Tick_ExpiresAtZeroWithoutGoingNegative()
    {
        CountdownModel model = new(3f);

        bool expired = model.Tick(4f);

        Assert.That(expired, Is.True);
        Assert.That(model.RemainingSeconds, Is.Zero);
    }

    [Test]
    public void Tick_ReportsExpirationOnlyOnce()
    {
        CountdownModel model = new(1f);

        Assert.That(model.Tick(1f), Is.True);
        Assert.That(model.Tick(1f), Is.False);
    }
}

}
