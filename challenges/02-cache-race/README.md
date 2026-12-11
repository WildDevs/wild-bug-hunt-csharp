# 02-cache-race: Two requests, one load

## Scenario

A cache loads a value asynchronously. Two callers ask for the same cold key before the first load finishes, so both start their own load.

## Your task

Fix `ValueCache.GetAsync` so concurrent callers for the same key share one in-flight load.

Do not edit the tests. The passing behavior must stay correct.

## Run

```bash
./scripts/bug-hunt.sh check 02-cache-race
```

On Windows: `scripts\bug-hunt.cmd check 02-cache-race`.

## Expected behavior

The loader runs once, both callers receive the same value, and a warm key does not load again.

## Hint

```bash
./scripts/bug-hunt.sh hint 02-cache-race
```

On Windows: `scripts\bug-hunt.cmd hint 02-cache-race`.
