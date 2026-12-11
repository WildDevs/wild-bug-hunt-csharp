# Hints

## Hint 1

Which side effect happens before the permission check?

## Hint 2

An authorization failure must not leave a write behind.

## Hint 3

Move the owner/admin check directly after `store.Get`, before constructing and saving the updated document.
