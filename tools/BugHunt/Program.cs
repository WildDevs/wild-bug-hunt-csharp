using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace WildBugHunt.Tools;

/// <summary>
/// Cross-platform runner for the C# track. The challenge runner itself is a
/// normal .NET console project, so Windows, macOS and Linux use the same code.
/// </summary>
public static class Program
{
    private static readonly string Root = Directory.GetCurrentDirectory();
    private static readonly string ChallengesRoot = Path.Combine(Root, "challenges");
    private static readonly string StateRoot = Path.Combine(Root, ".bug-hunt");
    private static readonly string[] Levels = { "easy", "medium", "hard" };

    private sealed record Challenge(string Slug, string Title, string Level, string Directory);

    private sealed record Result(
        int Total,
        int Fixed,
        int Failed,
        IReadOnlyDictionary<string, int> LevelFixed,
        IReadOnlyDictionary<string, int> LevelTotal,
        IReadOnlyList<Challenge> Challenges,
        IReadOnlyDictionary<string, string> Status);

    public static void Main(string[] args)
    {
        try
        {
            string command = args.Length == 0 ? "list" : args[0];
            string[] rest = args.Length <= 1 ? Array.Empty<string>() : args[1..];
            switch (command)
            {
                case "list":
                    ListChallenges();
                    break;
                case "check":
                    Check(Arg(rest, 0, "check requires a challenge slug"));
                    break;
                case "hint":
                    Hint(Arg(rest, 0, "hint requires a challenge slug"), Arg(rest, 1, "1"));
                    break;
                case "test":
                    Test();
                    break;
                case "validate":
                    Validate();
                    break;
                case "solution":
                    Solution(Arg(rest, 0, "solution requires a challenge slug"));
                    break;
                case "result":
                    ResultCommand();
                    break;
                case "share":
                    Share();
                    break;
                case "help":
                case "-h":
                case "--help":
                    Usage();
                    break;
                default:
                    Usage();
                    Environment.Exit(2);
                    break;
            }
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.Message);
            Environment.Exit(2);
        }
    }

    private static string Arg(string[] args, int index, string fallback)
    {
        return index < args.Length && !string.IsNullOrWhiteSpace(args[index]) ? args[index] : fallback;
    }

    private static void Usage()
    {
        Console.WriteLine("""
            Wild Bug Hunt: C#

            Usage:
              ./scripts/bug-hunt.sh list              (Linux/macOS)
              scripts\\bug-hunt.cmd list              (Windows)
              ./scripts/bug-hunt.sh check <slug>
              ./scripts/bug-hunt.sh hint <slug> [1-3]
              ./scripts/bug-hunt.sh test
              ./scripts/bug-hunt.sh validate
              ./scripts/bug-hunt.sh solution <slug>
              ./scripts/bug-hunt.sh result
              ./scripts/bug-hunt.sh share
            """);
    }

    private static List<Challenge> Challenges()
    {
        List<Challenge> result = new();
        foreach (string directory in Directory.GetDirectories(ChallengesRoot).OrderBy(path => path, StringComparer.Ordinal))
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "challenge.json")));
            JsonElement root = document.RootElement;
            result.Add(new Challenge(
                Path.GetFileName(directory),
                root.GetProperty("title").GetString() ?? "",
                root.GetProperty("level").GetString() ?? "",
                directory));
        }
        return result;
    }

    private static Challenge ChallengeBySlug(string slug)
    {
        return Challenges().FirstOrDefault(challenge => challenge.Slug == slug)
            ?? throw new InvalidOperationException($"unknown challenge: {slug}");
    }

    private static string DotNet()
    {
        string? host = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH");
        if (string.IsNullOrWhiteSpace(host))
        {
            host = Environment.GetEnvironmentVariable("DOTNET_BIN");
        }
        if (string.IsNullOrWhiteSpace(host))
        {
            string? process = Environment.ProcessPath;
            if (process is not null
                && Path.GetFileNameWithoutExtension(process).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
            {
                host = process;
            }
        }
        return string.IsNullOrWhiteSpace(host) ? "dotnet" : host;
    }

    private static int Execute(IEnumerable<string> arguments, bool inheritOutput)
    {
        ProcessStartInfo start = new(DotNet())
        {
            WorkingDirectory = Root,
            UseShellExecute = false,
        };
        if (!inheritOutput)
        {
            start.RedirectStandardOutput = true;
            start.RedirectStandardError = true;
        }
        foreach (string argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using Process process = Process.Start(start) ?? throw new InvalidOperationException("could not start dotnet");
        if (!inheritOutput)
        {
            Task<string> output = process.StandardOutput.ReadToEndAsync();
            Task<string> error = process.StandardError.ReadToEndAsync();
            process.WaitForExit();
            Task.WaitAll(output, error);
        }
        else
        {
            process.WaitForExit();
        }
        return process.ExitCode;
    }

    private static int RunChallenge(Challenge challenge, bool verbose)
    {
        return Execute(new[]
        {
            "run",
            "--project",
            Path.Combine(challenge.Directory, "Challenge.csproj"),
            "-c",
            "Release",
        }, verbose);
    }

    private static void ListChallenges()
    {
        Console.WriteLine();
        Console.WriteLine("Wild Bug Hunt: C#");
        Console.WriteLine();
        Console.WriteLine($"{"ID",-34} {"LEVEL",-8} TITLE");
        Console.WriteLine($"{new string('-', 34)} {new string('-', 8)} {new string('-', 40)}");
        foreach (Challenge challenge in Challenges())
        {
            Console.WriteLine($"{challenge.Slug,-34} {challenge.Level,-8} {challenge.Title}");
        }
        Console.WriteLine();
        Console.WriteLine("Run one challenge with: ./scripts/bug-hunt.sh check <slug>");
    }

    private static void Check(string slug)
    {
        Challenge challenge = ChallengeBySlug(slug);
        Console.WriteLine();
        Console.WriteLine($"Running {slug}: {challenge.Title}");
        Console.WriteLine();
        int code = RunChallenge(challenge, true);
        if (code != 0)
        {
            Environment.Exit(code);
        }
    }

    private static List<string> ParseHints(string file)
    {
        List<string> hints = new();
        StringBuilder? current = null;
        foreach (string line in File.ReadAllLines(file))
        {
            if (line.StartsWith("## Hint ", StringComparison.Ordinal))
            {
                if (current is not null)
                {
                    hints.Add(current.ToString().Trim());
                }
                current = new StringBuilder();
            }
            else if (current is not null)
            {
                current.AppendLine(line);
            }
        }
        if (current is not null)
        {
            hints.Add(current.ToString().Trim());
        }
        return hints;
    }

    private static void Hint(string slug, string rawNumber)
    {
        Challenge challenge = ChallengeBySlug(slug);
        _ = int.TryParse(rawNumber, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number);
        if (number < 1)
        {
            number = 1;
        }
        List<string> hints = ParseHints(Path.Combine(challenge.Directory, "hints.md"));
        if (number > hints.Count)
        {
            Console.WriteLine($"Hint must be between 1 and {hints.Count}.");
            return;
        }
        Console.WriteLine();
        Console.WriteLine($"{slug} - Hint {number}/{hints.Count}");
        Console.WriteLine();
        Console.WriteLine(hints[number - 1]);
    }

    private static Result RunAll()
    {
        List<Challenge> all = Challenges();
        Dictionary<string, int> levelFixed = Levels.ToDictionary(level => level, _ => 0);
        Dictionary<string, int> levelTotal = Levels.ToDictionary(level => level, _ => 0);
        Dictionary<string, string> status = new();
        int fixedCount = 0;
        int failed = 0;
        foreach (Challenge challenge in all)
        {
            levelTotal[challenge.Level]++;
            int code = RunChallenge(challenge, false);
            if (code == 0)
            {
                fixedCount++;
                levelFixed[challenge.Level]++;
                status[challenge.Slug] = "passed";
            }
            else
            {
                failed++;
                status[challenge.Slug] = "failed";
            }
        }
        return new Result(all.Count, fixedCount, failed, levelFixed, levelTotal, all, status);
    }

    private static void Test()
    {
        List<Challenge> all = Challenges();
        int passed = 0;
        foreach (Challenge challenge in all)
        {
            int code = RunChallenge(challenge, false);
            if (code == 0)
            {
                passed++;
                Console.WriteLine($"PASS {challenge.Slug}");
            }
            else
            {
                Console.WriteLine($"FAIL {challenge.Slug}");
            }
        }
        Console.WriteLine();
        Console.WriteLine($"{passed}/{all.Count} challenges passed.");
        if (passed != all.Count)
        {
            Console.WriteLine("A fresh checkout is expected to have failing challenges.");
            Environment.Exit(1);
        }
    }

    private static string LevelLine(Result result)
    {
        return $"Easy {result.LevelFixed["easy"]}/{result.LevelTotal["easy"]} · "
            + $"Medium {result.LevelFixed["medium"]}/{result.LevelTotal["medium"]} · "
            + $"Hard {result.LevelFixed["hard"]}/{result.LevelTotal["hard"]}";
    }

    private static void ResultCommand()
    {
        Result result = RunAll();
        Directory.CreateDirectory(StateRoot);
        File.WriteAllText(Path.Combine(StateRoot, "result.json"), RenderJson(result));
        File.WriteAllText(Path.Combine(StateRoot, "result.md"), RenderMarkdown(result));
        File.WriteAllText(Path.Combine(StateRoot, "result.svg"), RenderSvg(result));
        Console.WriteLine();
        Console.WriteLine("Result written:");
        Console.WriteLine();
        Console.WriteLine("  .bug-hunt/result.json");
        Console.WriteLine("  .bug-hunt/result.md");
        Console.WriteLine("  .bug-hunt/result.svg");
        Console.WriteLine();
        Console.WriteLine($"{result.Fixed}/{result.Total} fixed.");
    }

    private static void Share()
    {
        Result result = RunAll();
        Console.WriteLine();
        Console.WriteLine("Wild Bug Hunt");
        Console.WriteLine($"{result.Fixed}/{result.Total} fixed");
        Console.WriteLine(LevelLine(result));
    }

    private static void Validate()
    {
        List<Challenge> all = Challenges();
        List<string> problems = new();
        Dictionary<string, int> counts = Levels.ToDictionary(level => level, _ => 0);
        if (all.Count != 9)
        {
            problems.Add($"expected 9 challenges, found {all.Count}");
        }
        foreach (Challenge challenge in all)
        {
            string jsonPath = Path.Combine(challenge.Directory, "challenge.json");
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(jsonPath));
            if (document.RootElement.GetProperty("id").GetString() != challenge.Slug)
            {
                problems.Add($"{challenge.Slug}: challenge.json id must match the folder");
            }
            if (counts.ContainsKey(challenge.Level))
            {
                counts[challenge.Level]++;
            }
            else
            {
                problems.Add($"{challenge.Slug}: invalid level");
            }
            foreach (string name in new[] { "README.md", "README.de.md", "hints.md", "Challenge.csproj" })
            {
                if (!File.Exists(Path.Combine(challenge.Directory, name)))
                {
                    problems.Add($"{challenge.Slug}: missing {name}");
                }
            }
            if (!Directory.Exists(Path.Combine(challenge.Directory, "src")))
            {
                problems.Add($"{challenge.Slug}: missing src/");
            }
            if (!File.Exists(Path.Combine(challenge.Directory, "tests", "Program.cs")))
            {
                problems.Add($"{challenge.Slug}: missing tests/Program.cs");
            }
            if (ParseHints(Path.Combine(challenge.Directory, "hints.md")).Count != 3)
            {
                problems.Add($"{challenge.Slug}: expected exactly 3 hints");
            }
            foreach (string name in new[] { "README.md", "README.de.md" })
            {
                string text = File.ReadAllText(Path.Combine(challenge.Directory, name));
                if (!text.Contains($"bug-hunt.sh check {challenge.Slug}", StringComparison.Ordinal))
                {
                    problems.Add($"{challenge.Slug}: {name} must name the run command");
                }
            }
        }
        foreach (string level in Levels)
        {
            if (counts[level] != 3)
            {
                problems.Add($"{level}: expected 3 challenges, found {counts[level]}");
            }
        }
        if (problems.Count > 0)
        {
            Console.Error.WriteLine("Challenge validation failed:");
            foreach (string problem in problems)
            {
                Console.Error.WriteLine($"- {problem}");
            }
            Environment.Exit(1);
        }
        Console.WriteLine("Challenge validation passed: 9 challenges (3 easy, 3 medium, 3 hard).");
    }

    private static void Solution(string slug)
    {
        Challenge challenge = ChallengeBySlug(slug);
        string target = Path.Combine(challenge.Directory, "SOLUTION.md");
        if (File.Exists(target))
        {
            Console.WriteLine($"{target} already exists.");
            return;
        }
        string template = File.ReadAllText(Path.Combine(Root, "docs", "solution-template.md"))
            .Replace("{{id}}", slug, StringComparison.Ordinal)
            .Replace("{{title}}", challenge.Title, StringComparison.Ordinal)
            .Replace("{{level}}", challenge.Level, StringComparison.Ordinal);
        File.WriteAllText(target, template);
        Console.WriteLine($"Created {target}. Fill it in and commit it in your fork.");
    }

    private static string RenderJson(Result result)
    {
        JsonObject root = new()
        {
            ["schemaVersion"] = 1,
            ["product"] = "Wild Bug Hunt",
            ["generatedAt"] = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
            ["totals"] = new JsonObject
            {
                ["challenges"] = result.Total,
                ["fixed"] = result.Fixed,
                ["failed"] = result.Failed,
                ["notStarted"] = 0,
                ["hintsUsed"] = 0,
            },
            ["levels"] = new JsonObject
            {
                ["easy"] = new JsonObject { ["fixed"] = result.LevelFixed["easy"], ["total"] = result.LevelTotal["easy"] },
                ["medium"] = new JsonObject { ["fixed"] = result.LevelFixed["medium"], ["total"] = result.LevelTotal["medium"] },
                ["hard"] = new JsonObject { ["fixed"] = result.LevelFixed["hard"], ["total"] = result.LevelTotal["hard"] },
            },
        };
        JsonArray challenges = new();
        foreach (Challenge challenge in result.Challenges)
        {
            challenges.Add(new JsonObject
            {
                ["id"] = challenge.Slug,
                ["title"] = challenge.Title,
                ["level"] = challenge.Level,
                ["status"] = result.Status[challenge.Slug],
                ["hintsUsed"] = 0,
                ["attempts"] = 0,
                ["elapsedMs"] = null,
            });
        }
        root["challenges"] = challenges;
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    private static string RenderMarkdown(Result result)
    {
        StringBuilder output = new();
        output.AppendLine("# Wild Bug Hunt: C#");
        output.AppendLine();
        output.AppendLine($"{result.Fixed}/{result.Total} fixed");
        output.AppendLine();
        output.AppendLine(LevelLine(result));
        output.AppendLine();
        output.AppendLine("| Challenge | Level | Status |");
        output.AppendLine("| --- | --- | --- |");
        foreach (Challenge challenge in result.Challenges)
        {
            output.AppendLine($"| {challenge.Title} | {challenge.Level} | {result.Status[challenge.Slug]} |");
        }
        return output.ToString();
    }

    private static string RenderSvg(Result result)
    {
        string label = System.Security.SecurityElement.Escape(LevelLine(result)) ?? "";
        return $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="640" height="176" viewBox="0 0 640 176" role="img" aria-label="Wild Bug Hunt: {result.Fixed}/{result.Total} fixed">
              <rect width="640" height="176" rx="14" fill="#0b0b0d"/>
              <rect x="24" y="24" width="592" height="128" rx="10" fill="#111114" stroke="#2a2a31"/>
              <text x="48" y="60" fill="#f4512b" font-family="Arial, Helvetica, sans-serif" font-size="14" font-weight="700" letter-spacing="2">WILD BUG HUNT</text>
              <text x="48" y="106" fill="#f5f5f5" font-family="Arial, Helvetica, sans-serif" font-size="32" font-weight="700">{result.Fixed}/{result.Total} fixed</text>
              <text x="48" y="128" fill="#a4a4ad" font-family="Arial, Helvetica, sans-serif" font-size="13">{label}</text>
            </svg>
            """;
    }
}
