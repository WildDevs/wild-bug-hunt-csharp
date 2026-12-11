# 04-wrong-status-code: The API blames the server

## Scenario

Validation errors are turned into status 500. The caller sees a server failure even though the request was invalid.

## Your task

Fix `Users.StatusForError` so validation errors become 400 and unexpected errors stay 500.

Do not edit the tests. The passing behavior must stay correct.

## Run

```bash
./scripts/bug-hunt.sh check 04-wrong-status-code
```

On Windows: `scripts\bug-hunt.cmd check 04-wrong-status-code`.

## Expected behavior

Missing email is 400, a valid user is 201, and an unexpected error is 500.

## Hint

```bash
./scripts/bug-hunt.sh hint 04-wrong-status-code
```

On Windows: `scripts\bug-hunt.cmd hint 04-wrong-status-code`.
