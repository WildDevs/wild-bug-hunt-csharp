# Wild Bug Hunt: C#

Nine small, deliberately broken C# projects for IT learners. Each challenge has
exactly one bug and a failing test. You repair the code until the tests pass.

This is the C# sibling of the JavaScript, Python and Java tracks. The challenge
IDs, levels and scenarios are the same.

## Requirements

- .NET 8 SDK or newer
- Bash
- Nothing else

No NuGet package, test framework, Docker, account or backend is required. The
tests use a tiny local harness so a fresh checkout runs with `dotnet run` only.

## Quick start

```bash
./scripts/bug-hunt.sh list
./scripts/bug-hunt.sh check 01-pagination-off-by-one
```

Open `challenges/<slug>/README.md` for the scenario, expected behavior and
hints. German translations are in `README.de.md`.

## Commands

```bash
./scripts/bug-hunt.sh list
./scripts/bug-hunt.sh check <slug>
./scripts/bug-hunt.sh hint <slug>
./scripts/bug-hunt.sh test
./scripts/bug-hunt.sh validate
./scripts/bug-hunt.sh solution <slug>
./scripts/bug-hunt.sh result
./scripts/bug-hunt.sh share
```

`check` runs the challenge project in Release mode. Each project compiles its
`src/` and `tests/` together with `shared/TestSupport.cs`.

## Challenges

| Level | Challenge |
| --- | --- |
| easy | 01-pagination-off-by-one |
| easy | 02-cache-race |
| easy | 03-lost-update |
| medium | 04-wrong-status-code |
| medium | 05-duplicate-slug |
| medium | 06-retry-duplicate |
| hard | 07-timezone-boundary |
| hard | 08-partial-transaction |
| hard | 09-auth-after-write |

## Branches

`main` is intentionally red: all nine challenges fail. The reference fixes live
on the `solutions` branch. Do not merge `solutions` into `main`.

A fresh clone is expected to show failing tests. A green checkout means the
challenge is solved.

## Layout

```text
challenges/<slug>/src/       broken production code
challenges/<slug>/tests/     visible tests, one console project per challenge
challenges/<slug>/Challenge.csproj
shared/TestSupport.cs        tiny test harness used by every challenge
scripts/bug-hunt.sh          local runner
```

## Test harness

The harness is intentionally small: `TestSupport.Equal`, `TestSupport.Check`,
`TestSupport.Throws`, and `TestSupport.Finish`. It prints one line per assertion
and exits non-zero on failure. A real test framework can be added later without
changing the challenge code.

## License

MIT
