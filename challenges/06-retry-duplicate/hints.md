# Hints

## Hint 1

Inspect the payload in `Submit`. What does the gateway receive on the second attempt?

## Hint 2

Without a key the gateway sees two independent charges.

## Hint 3

Add `idempotency_key` with `order.IdempotencyKey` to the payload sent by every attempt.
