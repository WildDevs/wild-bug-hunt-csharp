namespace WildBugHunt.Documents;

public static class Program
{
    public static void Main()
    {
        OwnerCanUpdateDocument();
        AdminCanUpdateDocument();
        ForbiddenUpdateDoesNotChangeDocument();
        TestSupport.Finish();
    }

    private static DocumentStore Store() => new(new[]
    {
        new Document("doc-1", "alice", "original"),
    });

    private static void OwnerCanUpdateDocument()
    {
        DocumentStore store = Store();
        Document updated = new DocumentService().Update(
            new User("alice", "member"), "doc-1", "updated", store);

        TestSupport.Equal("updated", updated.Content, "the owner sees the update");
        TestSupport.Equal("updated", store.Get("doc-1").Content, "the store contains the update");
    }

    private static void AdminCanUpdateDocument()
    {
        DocumentStore store = Store();
        new DocumentService().Update(new User("root", "admin"), "doc-1", "moderated", store);

        TestSupport.Equal("moderated", store.Get("doc-1").Content, "an admin can update the document");
    }

    private static void ForbiddenUpdateDoesNotChangeDocument()
    {
        DocumentStore store = Store();

        TestSupport.Throws<UnauthorizedAccessException>(
            () => new DocumentService().Update(new User("bob", "member"), "doc-1", "stolen", store),
            "a non-owner is rejected");

        TestSupport.Equal("original", store.Get("doc-1").Content, "the forbidden edit did not land");
    }
}
