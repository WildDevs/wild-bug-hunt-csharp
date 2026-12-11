# 03-lost-update: The counter loses updates

## Scenario

A counter reads a value and then writes it back. Two concurrent increments read the same old value and one update overwrites the other.

## Your task

Fix `Counter.Increment` with the store compare-and-set operation instead of an unconditional write.

Do not edit the tests. The passing behavior must stay correct.

## Run

```bash
./scripts/bug-hunt.sh check 03-lost-update
```

On Windows: `scripts\bug-hunt.cmd check 03-lost-update`.

## Expected behavior

Two concurrent increments produce 2; sequential increments keep working.

## Hint

```bash
./scripts/bug-hunt.sh hint 03-lost-update
```

On Windows: `scripts\bug-hunt.cmd hint 03-lost-update`.
