namespace WildBugHunt.Users;

public static class Program
{
    public static void Main()
    {
        MissingEmailIsAClientError();
        ValidUserIsCreated();
        UnexpectedErrorStaysAServerError();
        TestSupport.Finish();
    }

    private static void MissingEmailIsAClientError()
    {
        Response response = Users.CreateUser(new Dictionary<string, object?>());
        TestSupport.Equal(400, response.Status, "missing email is a client error");
        TestSupport.Equal("email is required", response.Body["error"], "the message is preserved");
    }

    private static void ValidUserIsCreated()
    {
        Response response = Users.CreateUser(new Dictionary<string, object?>
        {
            ["email"] = "ada@example.com",
        });
        TestSupport.Equal(201, response.Status, "a valid user is created");
        TestSupport.Equal("ada@example.com", response.Body["email"], "the email is returned");
    }

    private static void UnexpectedErrorStaysAServerError()
    {
        TestSupport.Equal(500, Users.StatusForError(new InvalidOperationException("database offline")),
            "an unexpected error stays a server error");
        TestSupport.Equal(400, Users.StatusForError(new ValidationException("bad input")),
            "validation is a client error");
    }
}
