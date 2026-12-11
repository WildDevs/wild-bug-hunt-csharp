namespace WildBugHunt.Documents;

public sealed record Document(string Id, string OwnerId, string Content);

public sealed class DocumentStore
{
    private readonly Dictionary<string, Document> _documents = new();

    public DocumentStore(IEnumerable<Document> initial)
    {
        foreach (Document document in initial)
        {
            _documents[document.Id] = document;
        }
    }

    public Document Get(string documentId)
    {
        if (!_documents.TryGetValue(documentId, out Document? document))
        {
            throw new ArgumentException($"unknown document: {documentId}");
        }
        return document;
    }

    public void Save(Document document) => _documents[document.Id] = document;
}

public sealed record User(string Id, string Role);

public sealed class DocumentService
{
    public Document Update(User user, string documentId, string content, DocumentStore store)
    {
        Document document = store.Get(documentId);
        Document updated = document with { Content = content };
        store.Save(updated);

        if (user.Role != "admin" && user.Id != document.OwnerId)
        {
            throw new UnauthorizedAccessException("forbidden");
        }

        return updated;
    }
}
