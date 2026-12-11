# 03-lost-update: Der Zähler verliert Aktualisierungen

## Szenario

Ein Zähler liest einen Wert und schreibt ihn zurück. Zwei gleichzeitige Inkremente lesen denselben alten Wert, und eine Aktualisierung überschreibt die andere.

## Aufgabe

Repariere `Counter.Increment` mit der Compare-and-Set-Operation des Stores statt eines bedingungslosen Schreibens.

Ändere die Tests nicht. Das korrekte Verhalten muss erhalten bleiben.

## Start

```bash
./scripts/bug-hunt.sh check 03-lost-update
```

Unter Windows: `scripts\bug-hunt.cmd check 03-lost-update`.

## Erwartetes Verhalten

Zwei gleichzeitige Inkremente ergeben 2; sequenzielle Inkremente funktionieren weiterhin.

## Hinweis

```bash
./scripts/bug-hunt.sh hint 03-lost-update
```

Unter Windows: `scripts\bug-hunt.cmd hint 03-lost-update`.
