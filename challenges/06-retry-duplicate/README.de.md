# 06-retry-duplicate: Der Retry hat doppelt abgebucht

## Szenario

Der Payment-Service wiederholt einen Timeout, sendet aber keinen Idempotenzschlüssel. Das Gateway kann nicht erkennen, dass die zweite Anfrage dieselbe Abbuchung ist.

## Aufgabe

Repariere `PaymentService.Submit`, sodass jeder Versuch den Idempotenzschlüssel der Bestellung sendet.

Ändere die Tests nicht. Das korrekte Verhalten muss erhalten bleiben.

## Start

```bash
./scripts/bug-hunt.sh check 06-retry-duplicate
```

Unter Windows: `scripts\bug-hunt.cmd check 06-retry-duplicate`.

## Erwartetes Verhalten

Ein Timeout mit anschließendem Retry erreicht das Gateway einmal, und der Beleg wird zurückgegeben.

## Hinweis

```bash
./scripts/bug-hunt.sh hint 06-retry-duplicate
```

Unter Windows: `scripts\bug-hunt.cmd hint 06-retry-duplicate`.
