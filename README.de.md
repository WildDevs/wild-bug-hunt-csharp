# Wild Bug Hunt: C#

Neun kleine, absichtlich kaputte C#-Projekte für IT-Lernende. Jede Challenge
enthält genau einen Bug und einen fehlschlagenden Test. Du reparierst den Code,
bis die Tests grün sind.

Das ist die C#-Variante der JavaScript-, Python- und Java-Tracks. Challenge-IDs
und Szenarien sind identisch.

Alle Sprach-Tracks stehen im [Wild-Bug-Hunt-Hub](https://git.wild-devs.net/WildDevs/wild-bug-hunt).

## Voraussetzungen

- .NET 8 SDK oder neuer
- Bash unter Linux/macOS oder `cmd` unter Windows
- Sonst nichts

Kein NuGet-Paket, Test-Framework, Docker, Account oder Backend nötig. Die Tests
nutzen einen kleinen lokalen Harness, damit ein frischer Checkout nur
`dotnet run` braucht. Der Runner ist ein normales .NET-Konsolenprojekt.

## Schnellstart

```bash
./scripts/bug-hunt.sh list
./scripts/bug-hunt.sh check 01-pagination-off-by-one
```

Unter Windows: `scripts\bug-hunt.cmd list` und
`scripts\bug-hunt.cmd check 01-pagination-off-by-one`.

Öffne `challenges/<slug>/README.de.md` für Szenario, erwartetes Verhalten und
Hinweise. Die englische Fassung liegt in `README.md`.

## Befehle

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

Unter Windows `./scripts/bug-hunt.sh` durch `scripts\bug-hunt.cmd` ersetzen.

`check` startet das Challenge-Projekt im Release-Modus. Jedes Projekt kompiliert
`src/` und `tests/` zusammen mit `shared/TestSupport.cs`.

## Challenges

| Level | Challenge |
| --- | --- |
| easy | 01-pagination-off-by-one |
| medium | 02-cache-race |
| hard | 03-lost-update |
| easy | 04-wrong-status-code |
| easy | 05-duplicate-slug |
| medium | 06-retry-duplicate |
| medium | 07-timezone-boundary |
| hard | 08-partial-transaction |
| hard | 09-auth-after-write |

## Branches

`main` ist absichtlich rot: alle neun Challenges schlagen fehl. Die
Referenzlösungen liegen auf `solutions`. `solutions` wird nicht nach `main`
gemergt.

Ein frischer Checkout zeigt erwartungsgemäß rote Tests. Ein grüner Checkout
bedeutet, dass die Challenge gelöst ist.

## Struktur

```text
challenges/<slug>/src/       kaputter Produktionscode
challenges/<slug>/tests/     sichtbare Tests, ein Konsolenprojekt pro Challenge
challenges/<slug>/Challenge.csproj
shared/TestSupport.cs        kleiner Test-Harness für alle Challenges
scripts/bug-hunt.sh          lokaler Runner
```

## Test-Harness

Der Harness ist absichtlich klein: `TestSupport.Equal`, `TestSupport.Check`,
`TestSupport.Throws` und `TestSupport.Finish`. Er gibt eine Zeile pro Assertion
aus und beendet sich bei Fehlern mit einem Fehlercode. Ein echtes Test-Framework
kann später ergänzt werden, ohne den Challenge-Code zu ändern.

## Lizenz

[MIT](LICENSE). Siehe [LICENSE](LICENSE) für den vollständigen Text.
