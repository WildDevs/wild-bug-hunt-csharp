namespace WildBugHunt.Pagination;

public static class Pagination
{
    public static List<T> Paginate<T>(IReadOnlyList<T> items, int page, int pageSize)
    {
        int safePage = Math.Max(1, page);
        int safeSize = Math.Max(1, pageSize);
        int start = (safePage - 1) * safeSize;
        int end = Math.Min(start + safeSize - 1, items.Count);

        if (start >= items.Count)
        {
            return new List<T>();
        }

        return items.Skip(start).Take(end - start).ToList();
    }
}
