# 07-timezone-boundary: Der Bericht ist einen Tag zu spät

## Szenario

Die Tagesgruppierung wandelt jeden Zeitpunkt vor der Datumsbildung nach UTC um. Ein später lokaler Zeitstempel landet auf dem vorherigen UTC-Tag.

## Aufgabe

Repariere `Days.DayKey`, sodass das Datum in der angeforderten Zeitzone gebildet wird.

Ändere die Tests nicht. Das korrekte Verhalten muss erhalten bleiben.

## Start

```bash
./scripts/bug-hunt.sh check 07-timezone-boundary
```

Unter Windows: `scripts\bug-hunt.cmd check 07-timezone-boundary`.

## Erwartetes Verhalten

23:30 UTC ist in Europe/Berlin bereits der nächste Tag, und Gruppen verwenden lokale Daten.

## Hinweis

```bash
./scripts/bug-hunt.sh hint 07-timezone-boundary
```

Unter Windows: `scripts\bug-hunt.cmd hint 07-timezone-boundary`.
