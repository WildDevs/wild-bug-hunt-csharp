# Hints

## Hint 1

Both threads read the same value before either writes. What does the second write overwrite?

## Hint 2

The store already offers `CompareAndSet`. An unconditional `Write` throws that protection away.

## Hint 3

Read, try `CompareAndSet(current, current + 1)`, and retry with a fresh read when it returns false.
