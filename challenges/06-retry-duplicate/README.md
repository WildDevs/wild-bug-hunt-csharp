# 06-retry-duplicate: The retry charged twice

## Scenario

The payment service retries a timeout but sends no idempotency key. The gateway cannot tell that the second request is the same charge.

## Your task

Fix `PaymentService.Submit` so every attempt sends the order idempotency key.

Do not edit the tests. The passing behavior must stay correct.

## Run

```bash
./scripts/bug-hunt.sh check 06-retry-duplicate
```

On Windows: `scripts\bug-hunt.cmd check 06-retry-duplicate`.

## Expected behavior

A timeout followed by a retry reaches the gateway once, and the receipt is returned.

## Hint

```bash
./scripts/bug-hunt.sh hint 06-retry-duplicate
```

On Windows: `scripts\bug-hunt.cmd hint 06-retry-duplicate`.
