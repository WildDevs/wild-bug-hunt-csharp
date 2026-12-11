# 08-partial-transaction: The failed transfer kept the debit

## Scenario

A transfer debits the source and then checks the limit. When the check rejects the transfer, the debit stays in place.

## Your task

Fix `TransferService.Transfer` so a rejected transfer restores both balances.

Do not edit the tests. The passing behavior must stay correct.

## Run

```bash
./scripts/bug-hunt.sh check 08-partial-transaction
```

On Windows: `scripts\bug-hunt.cmd check 08-partial-transaction`.

## Expected behavior

A valid transfer updates both accounts; a rejected transfer leaves source, target and unrelated accounts unchanged.

## Hint

```bash
./scripts/bug-hunt.sh hint 08-partial-transaction
```

On Windows: `scripts\bug-hunt.cmd hint 08-partial-transaction`.
