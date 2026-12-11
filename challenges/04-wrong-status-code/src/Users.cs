namespace WildBugHunt.Users;

public sealed class ValidationException : Exception
{
    public ValidationException(string message) : base(message)
    {
    }
}

public sealed record Response(int Status, Dictionary<string, object?> Body);

public static class Users
{
    public static int StatusForError(Exception error)
    {
        if (error is ValidationException)
        {
            return 500;
        }

        return 500;
    }

    public static Response CreateUser(IReadOnlyDictionary<string, object?> body)
    {
        try
        {
            if (!body.TryGetValue("email", out object? value)
                || value is null
                || string.IsNullOrWhiteSpace(value.ToString()))
            {
                throw new ValidationException("email is required");
            }

            return new Response(201, new Dictionary<string, object?>
            {
                ["email"] = value.ToString(),
            });
        }
        catch (Exception error)
        {
            return new Response(StatusForError(error), new Dictionary<string, object?>
            {
                ["error"] = error.Message,
            });
        }
    }
}
