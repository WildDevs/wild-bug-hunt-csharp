# 02-cache-race: Zwei Anfragen, ein Ladevorgang

## Szenario

Ein Cache lädt einen Wert asynchron. Zwei Aufrufer fragen denselben kalten Schlüssel an, bevor der erste Ladevorgang fertig ist, und starten beide einen eigenen Ladevorgang.

## Aufgabe

Repariere `ValueCache.GetAsync`, sodass gleichzeitige Aufrufer für denselben Schlüssel einen laufenden Ladevorgang teilen.

Ändere die Tests nicht. Das korrekte Verhalten muss erhalten bleiben.

## Start

```bash
./scripts/bug-hunt.sh check 02-cache-race
```

Unter Windows: `scripts\bug-hunt.cmd check 02-cache-race`.

## Erwartetes Verhalten

Der Loader läuft einmal, beide Aufrufer erhalten denselben Wert, und ein warmer Schlüssel lädt nicht erneut.

## Hinweis

```bash
./scripts/bug-hunt.sh hint 02-cache-race
```

Unter Windows: `scripts\bug-hunt.cmd hint 02-cache-race`.
