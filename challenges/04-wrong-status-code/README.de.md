# 04-wrong-status-code: Die API gibt dem Server die Schuld

## Szenario

Validierungsfehler werden zu Status 500. Der Aufrufer sieht einen Serverfehler, obwohl die Anfrage ungültig war.

## Aufgabe

Repariere `Users.StatusForError`, sodass Validierungsfehler zu 400 werden und unerwartete Fehler 500 bleiben.

Ändere die Tests nicht. Das korrekte Verhalten muss erhalten bleiben.

## Start

```bash
./scripts/bug-hunt.sh check 04-wrong-status-code
```

Unter Windows: `scripts\bug-hunt.cmd check 04-wrong-status-code`.

## Erwartetes Verhalten

Fehlende E-Mail ist 400, ein gültiger Nutzer ist 201, und ein unerwarteter Fehler ist 500.

## Hinweis

```bash
./scripts/bug-hunt.sh hint 04-wrong-status-code
```

Unter Windows: `scripts\bug-hunt.cmd hint 04-wrong-status-code`.
