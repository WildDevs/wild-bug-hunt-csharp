# 05-duplicate-slug: Two titles, one URL

## Scenario

The slugger keeps uppercase letters. "Hello World" and "hello world" produce different URLs even though they are the same title.

## Your task

Fix `Slug.Slugify` so the slug is lowercase and punctuation collapses to single dashes.

Do not edit the tests. The passing behavior must stay correct.

## Run

```bash
./scripts/bug-hunt.sh check 05-duplicate-slug
```

On Windows: `scripts\bug-hunt.cmd check 05-duplicate-slug`.

## Expected behavior

Both spellings produce `hello-world`; surrounding punctuation and spaces are removed.

## Hint

```bash
./scripts/bug-hunt.sh hint 05-duplicate-slug
```

On Windows: `scripts\bug-hunt.cmd hint 05-duplicate-slug`.
