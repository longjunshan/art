namespace Art.Tests;

/// <summary>
/// A clock stopped at noon, on a day chosen by the test.
/// </summary>
class TestClock(DateOnly today) : TimeProvider
{
	public DateOnly Today { get; set; } = today;

	public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

	public override DateTimeOffset GetUtcNow() => new(Today, new TimeOnly(12, 0), TimeSpan.Zero);
}
