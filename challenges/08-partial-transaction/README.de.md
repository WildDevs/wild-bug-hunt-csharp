# 08-partial-transaction: Die fehlgeschlagene Überweisung behielt die Abbuchung

## Szenario

Eine Überweisung belastet die Quelle und prüft danach das Limit. Wenn die Prüfung ablehnt, bleibt die Belastung stehen.

## Aufgabe

Repariere `TransferService.Transfer`, sodass eine abgelehnte Überweisung beide Kontostände wiederherstellt.

Ändere die Tests nicht. Das korrekte Verhalten muss erhalten bleiben.

## Start

```bash
./scripts/bug-hunt.sh check 08-partial-transaction
```

Unter Windows: `scripts\bug-hunt.cmd check 08-partial-transaction`.

## Erwartetes Verhalten

Eine gültige Überweisung aktualisiert beide Konten; eine abgelehnte Überweisung lässt Quelle, Ziel und unbeteiligte Konten unverändert.

## Hinweis

```bash
./scripts/bug-hunt.sh hint 08-partial-transaction
```

Unter Windows: `scripts\bug-hunt.cmd hint 08-partial-transaction`.
