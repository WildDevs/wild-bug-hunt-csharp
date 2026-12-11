# Hints

## Hint 1

Follow the balance through a rejected transfer: debit, reject, then what remains?

## Hint 2

The debit happens before validation; the credit never happens.

## Hint 3

Snapshot both balances before the mutation and restore both in a `catch` block before rethrowing.
