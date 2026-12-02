namespace CampusEvents.Services;

public sealed class CampusTimeProvider(TimeProvider clock, TimeZoneInfo campusTimeZone) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => clock.GetUtcNow();

    public override TimeZoneInfo LocalTimeZone => campusTimeZone;
}
