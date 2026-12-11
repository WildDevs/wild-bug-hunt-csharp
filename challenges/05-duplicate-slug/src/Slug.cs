using System.Text.RegularExpressions;

namespace WildBugHunt.Slug;

public static class Slug
{
    public static string Slugify(string value)
    {
        return Regex.Replace(value.Trim(), "[^a-zA-Z0-9]+", "-").Trim('-');
    }
}
