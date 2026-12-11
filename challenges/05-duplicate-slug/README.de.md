# 05-duplicate-slug: Zwei Titel, eine URL

## Szenario

Der Slug-Builder behält Großbuchstaben. "Hello World" und "hello world" erzeugen verschiedene URLs, obwohl sie denselben Titel meinen.

## Aufgabe

Repariere `Slug.Slugify`, sodass der Slug kleingeschrieben ist und Satzzeichen zu einzelnen Bindestrichen werden.

Ändere die Tests nicht. Das korrekte Verhalten muss erhalten bleiben.

## Start

```bash
./scripts/bug-hunt.sh check 05-duplicate-slug
```

Unter Windows: `scripts\bug-hunt.cmd check 05-duplicate-slug`.

## Erwartetes Verhalten

Beide Schreibweisen ergeben `hello-world`; umgebende Satzzeichen und Leerzeichen werden entfernt.

## Hinweis

```bash
./scripts/bug-hunt.sh hint 05-duplicate-slug
```

Unter Windows: `scripts\bug-hunt.cmd hint 05-duplicate-slug`.
