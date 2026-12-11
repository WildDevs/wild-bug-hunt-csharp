using WildBugHunt.Pagination;

namespace WildBugHunt.Pagination;

public static class Program
{
    public static void Main()
    {
        ReturnsTheRequestedPage();
        ReturnsAShortLastPage();
        ReturnsAnEmptyPageAfterTheEnd();
        TestSupport.Finish();
    }

    private static void ReturnsTheRequestedPage()
    {
        List<int> items = new() { 1, 2, 3, 4, 5, 6, 7 };
        TestSupport.Check(
            Pagination.Paginate(items, 2, 3).SequenceEqual(new[] { 4, 5, 6 }),
            "page two has three items");
    }

    private static void ReturnsAShortLastPage()
    {
        List<int> items = new() { 1, 2, 3, 4, 5, 6, 7 };
        TestSupport.Check(
            Pagination.Paginate(items, 3, 3).SequenceEqual(new[] { 7 }),
            "last page is short but complete");
    }

    private static void ReturnsAnEmptyPageAfterTheEnd()
    {
        List<int> items = new() { 1, 2, 3 };
        TestSupport.Check(
            Pagination.Paginate(items, 4, 3).Count == 0,
            "page after the end is empty");
    }
}
