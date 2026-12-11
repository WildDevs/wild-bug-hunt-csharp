# Hints

## Hint 1

Write down the start and end index for page 2 with page size 3.

## Hint 2

`Take` receives a count, not an end index. The current end drops one item from every full page.

## Hint 3

Use `start + pageSize` as the end and clamp it to `items.Count`.
