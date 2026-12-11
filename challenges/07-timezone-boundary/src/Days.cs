using System.Globalization;

namespace WildBugHunt.Days;

public static class Days
{
    public static string DayKey(DateTimeOffset instant, string timeZone)
    {
        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        DateTimeOffset local = TimeZoneInfo.ConvertTime(instant, zone);
        return local.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    public static Dictionary<string, List<DateTimeOffset>> GroupByDay(
        IEnumerable<DateTimeOffset> instants,
        string timeZone)
    {
        Dictionary<string, List<DateTimeOffset>> grouped = new();
        foreach (DateTimeOffset instant in instants)
        {
            string key = DayKey(instant, timeZone);
            if (!grouped.TryGetValue(key, out List<DateTimeOffset>? bucket))
            {
                bucket = new List<DateTimeOffset>();
                grouped[key] = bucket;
            }
            bucket.Add(instant);
        }
        return grouped;
    }
}
