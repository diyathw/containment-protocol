using ContainmentProtocol.Repair;
using NUnit.Framework;

namespace ContainmentProtocol.Tests
{

public sealed class RepairProgressModelTests
{
    [Test]
    public void Add_ClampsAtTarget()
    {
        RepairProgressModel model = new(100f);

        model.Add(60f);
        float applied = model.Add(60f);

        Assert.That(applied, Is.EqualTo(40f));
        Assert.That(model.Current, Is.EqualTo(100f));
        Assert.That(model.IsComplete, Is.True);
    }

    [Test]
    public void Add_RejectsNegativeContribution()
    {
        RepairProgressModel model = new(100f);

        Assert.Throws<System.ArgumentOutOfRangeException>(() => model.Add(-1f));
    }
}

}
