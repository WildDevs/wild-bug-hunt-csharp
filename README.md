# Wild Bug Hunt: C\#

<div align="center">

<img src="docs/assets/hero-csharp.svg" alt="Wild Bug Hunt: C# terminal banner" width="900">

<p><strong>Nine broken projects. One bug each. Learn to read the failure.</strong></p>

<a href="https://git.wild-devs.net/WildDevs/wild-bug-hunt-csharp/actions"><img src="https://img.shields.io/badge/CI-Gitea%20Actions-2088FF?logo=gitea&logoColor=white" alt="CI"></a>
<a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-blue.svg" alt="License: MIT"></a>
<a href="https://discord.wild-devs.net"><img src="https://img.shields.io/badge/Discord-join%20the%20community-5865F2?logo=discord&logoColor=white" alt="Discord"></a>

</div>

A hands-on debugging playground for IT learners. Nine small C# projects, each
with one realistic bug and a failing test. Read the failure, form a hypothesis,
change the smallest amount of code, and run the test again. The failing test is
the lesson.

The track uses the .NET SDK directly. There is no NuGet package, no test
framework, no Docker, no account and no backend. .NET 8 or newer is enough. The
runner is a normal .NET console project, so Windows, macOS and Linux use the
same logic.

Built by [Wild Devs](https://wild-devs.net). Questions and feedback are welcome
in the [Discord](https://discord.wild-devs.net).

All language tracks are listed in the [Wild Bug Hunt hub](https://git.wild-devs.net/WildDevs/wild-bug-hunt).

## Requirements

- .NET 8 SDK or newer
- Bash on Linux/macOS, or `cmd` on Windows
- Nothing else

## Quick start

```bash
git clone https://git.wild-devs.net/WildDevs/wild-bug-hunt-csharp.git
cd wild-bug-hunt-csharp
```

Linux and macOS:

```bash
./scripts/bug-hunt.sh list
./scripts/bug-hunt.sh check 01-pagination-off-by-one
```

Windows:

```bat
scripts\bug-hunt.cmd list
scripts\bug-hunt.cmd check 01-pagination-off-by-one
```

Open `challenges/01-pagination-off-by-one/README.md` for the scenario, the
expected behavior and three hints. German translations are in `README.de.md`.

`./scripts/bug-hunt.sh test` is expected to fail on a fresh checkout. Every
challenge starts red on `main`; that is the exercise, not a broken project.

## Why this exists

Most debugging practice is either a quiz with an answer or a large codebase
where the bug is hidden from view. This playground is smaller and more honest:
one project, one bug, one failing test. You can see the whole system, run it
locally and explain the fix in a writeup.

The challenges cover the failures that show up in real code: an off-by-one page
boundary, a cache race, an overwritten counter, a wrong status code, a duplicate
slug, a retried payment, a time-zone boundary, a half-applied transfer and an
authorization check after the write. Each one leaves room for a small, correct
fix and a clear explanation.

## What you get

- Nine challenges across easy, medium and hard.
- A visible, deterministic test method for every challenge.
- Three hints per challenge, revealed one at a time.
- A local result with JSON, Markdown and SVG output.
- A `SOLUTION.md` writeup flow for a portfolio or a Discord post.
- A reference fix on the `solutions` branch when you are stuck.
- No NuGet restore, no build tool install, no backend.

## Commands

```bash
./scripts/bug-hunt.sh list
./scripts/bug-hunt.sh check <slug>
./scripts/bug-hunt.sh hint <slug> [1-3]
./scripts/bug-hunt.sh test
./scripts/bug-hunt.sh validate
./scripts/bug-hunt.sh solution <slug>
./scripts/bug-hunt.sh result
./scripts/bug-hunt.sh share
```

On Windows, replace `./scripts/bug-hunt.sh` with `scripts\bug-hunt.cmd`. The
`.sh` wrapper only starts the .NET runner; it contains no Bash logic.

`check` runs the challenge project in Release mode. Each project compiles its
`src/` and `tests/` together with `shared/TestSupport.cs`. `result` writes
`.bug-hunt/result.json`, `.bug-hunt/result.md` and `.bug-hunt/result.svg`;
`share` prints a copyable block and never uploads anything.

## Challenges

| Level | Challenge | Focus |
| --- | --- | --- |
| Easy | `01-pagination-off-by-one` | boundaries, lists, tests |
| Medium | `02-cache-race` | tasks, async, cache |
| Hard | `03-lost-update` | compare-and-set, concurrency |
| Easy | `04-wrong-status-code` | HTTP, errors, status codes |
| Easy | `05-duplicate-slug` | strings, normalization |
| Medium | `06-retry-duplicate` | retries, idempotency, state |
| Medium | `07-timezone-boundary` | time zones, date boundaries |
| Hard | `08-partial-transaction` | transactions, rollback |
| Hard | `09-auth-after-write` | authorization, side effects |

The nine challenge IDs and scenarios match the other language tracks. The C#
ports are idiomatic implementations, not line-by-line translations.

## Layout

```text
challenges/<slug>/src/       broken production code
challenges/<slug>/tests/     visible tests, one console project per challenge
challenges/<slug>/Challenge.csproj
shared/TestSupport.cs        tiny test harness used by every challenge
tools/BugHunt/               cross-platform .NET runner
scripts/bug-hunt.sh          Linux/macOS wrapper
scripts/bug-hunt.cmd         Windows wrapper
```

## How it works

Work inside one challenge at a time. Read the scenario, run the test project,
form a hypothesis, and change the smallest amount of code that proves it. Do
not edit the tests. The point is to understand the root cause, not to make the
output look green.

The tests are deterministic. They do not use the network, the clock or random
values. If a test fails, the failure is in the project.

The harness is intentionally small: `TestSupport.Equal`, `TestSupport.Check`,
`TestSupport.Throws` and `TestSupport.Finish`. It prints one line per assertion
and exits non-zero on failure. A real test framework can be added later without
changing the challenge code.

`main` is intentionally red; `solutions` is the green reference. Do not merge
`solutions` into `main`.

## German

Die deutsche Einstiegsseite liegt in [README.de.md](README.de.md).

## Community

Built by [Wild Devs](https://wild-devs.net). Join the
[Discord](https://discord.wild-devs.net) for questions, feedback and show and
tell. Contributions are welcome; open an issue with a concrete challenge idea
or a failing edge case.

## License

[MIT](LICENSE). See [LICENSE](LICENSE) for the full text.
