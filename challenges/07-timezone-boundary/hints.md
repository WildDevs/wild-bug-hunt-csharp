# Hints

## Hint 1

What date is 2026-01-01T23:30Z in Berlin? What date does the code produce?

## Hint 2

`UtcDateTime` discards the requested zone.

## Hint 3

Use `TimeZoneInfo.FindSystemTimeZoneById(timeZone)` and convert the instant before taking the date.
