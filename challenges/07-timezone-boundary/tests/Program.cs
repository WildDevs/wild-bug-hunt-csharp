using System.Globalization;

namespace WildBugHunt.Days;

public static class Program
{
    public static void Main()
    {
        LocalMidnightBelongsToTheNextLocalDay();
        LocalTimeIsNotUtcTime();
        GroupsUseTheRequestedZone();
        TestSupport.Finish();
    }

    private static void LocalMidnightBelongsToTheNextLocalDay()
    {
        DateTimeOffset instant = DateTimeOffset.Parse("2026-01-01T23:30:00Z", CultureInfo.InvariantCulture);
        TestSupport.Equal("2026-01-02", Days.DayKey(instant, "Europe/Berlin"),
            "23:30 UTC is already the next day in Berlin");
    }

    private static void LocalTimeIsNotUtcTime()
    {
        DateTimeOffset instant = DateTimeOffset.Parse("2026-01-01T10:00:00Z", CultureInfo.InvariantCulture);
        TestSupport.Equal("2026-01-01", Days.DayKey(instant, "Europe/Berlin"),
            "a normal local time stays on the same day");
    }

    private static void GroupsUseTheRequestedZone()
    {
        List<DateTimeOffset> instants = new()
        {
            DateTimeOffset.Parse("2026-01-01T10:00:00Z", CultureInfo.InvariantCulture),
            DateTimeOffset.Parse("2026-01-01T23:30:00Z", CultureInfo.InvariantCulture),
            DateTimeOffset.Parse("2026-01-02T00:30:00Z", CultureInfo.InvariantCulture),
        };

        Dictionary<string, List<DateTimeOffset>> grouped = Days.GroupByDay(instants, "Europe/Berlin");

        TestSupport.Equal(2, grouped.Count, "two local days are produced");
        TestSupport.Equal(1, grouped["2026-01-01"].Count, "the first local day has one instant");
        TestSupport.Equal(2, grouped["2026-01-02"].Count, "both late instants share the next local day");
    }
}
