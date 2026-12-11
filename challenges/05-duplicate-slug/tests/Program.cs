namespace WildBugHunt.Slug;

public static class Program
{
    public static void Main()
    {
        TwoTitlesProduceTheSameSlug();
        PunctuationAndSpacesCollapse();
        AlreadyLowercaseInputIsStable();
        TestSupport.Finish();
    }

    private static void TwoTitlesProduceTheSameSlug()
    {
        TestSupport.Equal("hello-world", Slug.Slugify("Hello World"), "mixed case becomes lowercase");
        TestSupport.Equal("hello-world", Slug.Slugify("hello world"), "already lowercase stays stable");
    }

    private static void PunctuationAndSpacesCollapse()
    {
        TestSupport.Equal("clean-code", Slug.Slugify("  Clean, Code!  "), "punctuation is removed");
    }

    private static void AlreadyLowercaseInputIsStable()
    {
        TestSupport.Equal("java-basics", Slug.Slugify("Java Basics"), "words are joined with one dash");
    }
}
