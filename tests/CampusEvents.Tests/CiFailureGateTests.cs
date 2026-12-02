namespace CampusEvents.Tests;

public class CiFailureGateTests
{
    [Fact]
    public void ControlledFailureDemonstratesCiGate()
    {
        Assert.True(false, "Intentional CI gate exercise; this branch must never be merged.");
    }
}
