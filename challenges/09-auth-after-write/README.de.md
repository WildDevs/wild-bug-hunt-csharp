# 09-auth-after-write: Die verbotene Änderung landete trotzdem

## Szenario

Der Document-Service speichert den neuen Inhalt und prüft danach die Berechtigung. Eine verbotene Anfrage erhält einen Fehler, nachdem die Änderung bereits gespeichert wurde.

## Aufgabe

Repariere `DocumentService.Update`, sodass die Berechtigung vor dem Schreiben entschieden wird.

Ändere die Tests nicht. Das korrekte Verhalten muss erhalten bleiben.

## Start

```bash
./scripts/bug-hunt.sh check 09-auth-after-write
```

Unter Windows: `scripts\bug-hunt.cmd check 09-auth-after-write`.

## Erwartetes Verhalten

Owner und Admin können bearbeiten; ein Nicht-Owner erhält `forbidden`, und der gespeicherte Inhalt bleibt unverändert.

## Hinweis

```bash
./scripts/bug-hunt.sh hint 09-auth-after-write
```

Unter Windows: `scripts\bug-hunt.cmd hint 09-auth-after-write`.
