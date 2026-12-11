# 01-pagination-off-by-one: Die letzte Seite ist zu kurz

## Szenario

Ein Listen-Endpunkt schneidet eine Seite mit einem Endindex, der um eins zu klein ist. Volle Seiten verlieren ihr letztes Element.

## Aufgabe

Repariere `Pagination.Paginate`, sodass eine volle Seite genau `pageSize` Elemente enthält.

Ändere die Tests nicht. Das korrekte Verhalten muss erhalten bleiben.

## Start

```bash
./scripts/bug-hunt.sh check 01-pagination-off-by-one
```

Unter Windows: `scripts\bug-hunt.cmd check 01-pagination-off-by-one`.

## Erwartetes Verhalten

Die angeforderte Seite enthält den vollen Bereich, die letzte Seite ist kurz, und eine Seite nach dem Ende ist leer.

## Hinweis

```bash
./scripts/bug-hunt.sh hint 01-pagination-off-by-one
```

Unter Windows: `scripts\bug-hunt.cmd hint 01-pagination-off-by-one`.
