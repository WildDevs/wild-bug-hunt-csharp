# 09-auth-after-write: The forbidden edit still landed

## Scenario

The document service saves the new content and then checks authorization. A forbidden request gets an error after the change is already stored.

## Your task

Fix `DocumentService.Update` so authorization is decided before the write.

Do not edit the tests. The passing behavior must stay correct.

## Run

```bash
./scripts/bug-hunt.sh check 09-auth-after-write
```

On Windows: `scripts\bug-hunt.cmd check 09-auth-after-write`.

## Expected behavior

The owner and an admin can update; a non-owner gets `forbidden` and the stored content is unchanged.

## Hint

```bash
./scripts/bug-hunt.sh hint 09-auth-after-write
```

On Windows: `scripts\bug-hunt.cmd hint 09-auth-after-write`.
