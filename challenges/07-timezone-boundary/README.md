# 07-timezone-boundary: The report is one day late

## Scenario

Daily grouping converts every instant to UTC before taking the date. A late local timestamp lands on the previous UTC day.

## Your task

Fix `Days.DayKey` so the date is taken in the requested time zone.

Do not edit the tests. The passing behavior must stay correct.

## Run

```bash
./scripts/bug-hunt.sh check 07-timezone-boundary
```

On Windows: `scripts\bug-hunt.cmd check 07-timezone-boundary`.

## Expected behavior

23:30 UTC is already the next day in Europe/Berlin, and groups use local dates.

## Hint

```bash
./scripts/bug-hunt.sh hint 07-timezone-boundary
```

On Windows: `scripts\bug-hunt.cmd hint 07-timezone-boundary`.
