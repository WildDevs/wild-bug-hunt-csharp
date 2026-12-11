namespace WildBugHunt;

/// <summary>
/// Minimal test harness. The track deliberately has no NuGet or test framework
/// dependency, so each challenge runs with `dotnet run`.
/// </summary>
public static class TestSupport
{
    private static int _passed;
    private static int _failed;

    public static void Equal<T>(T expected, T actual, string label)
    {
        if (EqualityComparer<T>.Default.Equals(expected, actual))
        {
            _passed++;
            Console.WriteLine($"ok   {label}");
        }
        else
        {
            _failed++;
            Console.WriteLine($"FAIL {label}: expected {expected} but was {actual}");
        }
    }

    public static void Check(bool condition, string label)
    {
        if (condition)
        {
            _passed++;
            Console.WriteLine($"ok   {label}");
        }
        else
        {
            _failed++;
            Console.WriteLine($"FAIL {label}");
        }
    }

    public static void Throws<TException>(Action action, string label) where TException : Exception
    {
        try
        {
            action();
            _failed++;
            Console.WriteLine($"FAIL {label}: expected {typeof(TException).Name}");
        }
        catch (TException)
        {
            _passed++;
            Console.WriteLine($"ok   {label}");
        }
        catch (Exception error)
        {
            _failed++;
            Console.WriteLine($"FAIL {label}: expected {typeof(TException).Name} but got {error.GetType().Name}");
        }
    }

    public static void Finish()
    {
        Console.WriteLine();
        Console.WriteLine($"{_passed} passed, {_failed} failed");
        if (_failed > 0)
        {
            Environment.Exit(1);
        }
    }
}
