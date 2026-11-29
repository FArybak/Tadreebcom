namespace TestSupport;

// A clock the tests control. FakeTimeProvider cannot go backwards, so a test could not reset it.
public sealed class TestClock : TimeProvider
{
    // 12:00 in Jordan, so "today" is 2026-06-01. June is UTC+3 in every version of the tz database.
    public static readonly DateTimeOffset DefaultStart = new(2026, 6, 1, 9, 0, 0, TimeSpan.Zero);

    private DateTimeOffset _now = DefaultStart;

    public TestClock() { }
    public TestClock(DateTimeOffset start) => _now = start;

    public override DateTimeOffset GetUtcNow() => _now;

    public void Advance(TimeSpan by) => _now += by;
    public void Reset() => _now = DefaultStart;
}