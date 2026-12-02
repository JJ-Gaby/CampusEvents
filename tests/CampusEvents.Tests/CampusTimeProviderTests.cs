using CampusEvents.Services;
using Microsoft.Extensions.Time.Testing;

namespace CampusEvents.Tests;

public class CampusTimeProviderTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    public void PuertoRicoRemainsUtcMinusFourWhenHostUsesAnotherZone(int month)
    {
        var utc = new DateTimeOffset(2026, month, 15, 16, 0, 0, TimeSpan.Zero);
        var hostClock = new FakeTimeProvider(utc);
        hostClock.SetLocalTimeZone(TimeZoneInfo.Utc);
        var clock = new CampusTimeProvider(hostClock,
            TimeZoneInfo.FindSystemTimeZoneById("SA Western Standard Time"));

        Assert.Equal(16, hostClock.GetLocalNow().Hour);
        Assert.Equal(new DateTime(2026, month, 15, 12, 0, 0), clock.GetLocalNow().DateTime);
        Assert.Equal(TimeSpan.FromHours(-4), clock.GetLocalNow().Offset);
        Assert.Equal(utc, clock.GetUtcNow());
    }

    [Fact]
    public void EligibilityBoundaryUsesCampusWallTimeIndependentlyOfHostZone()
    {
        var hostClock = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 15, 59, 59, TimeSpan.Zero));
        hostClock.SetLocalTimeZone(TimeZoneInfo.Utc);
        var clock = new CampusTimeProvider(hostClock,
            TimeZoneInfo.FindSystemTimeZoneById("SA Western Standard Time"));
        var start = new DateTime(2026, 4, 15, 12, 0, 0);

        Assert.True(start > clock.GetLocalNow().DateTime);
        hostClock.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(start, clock.GetLocalNow().DateTime);
        Assert.False(start > clock.GetLocalNow().DateTime);
        hostClock.Advance(TimeSpan.FromSeconds(1));
        Assert.False(start > clock.GetLocalNow().DateTime);
    }
}
