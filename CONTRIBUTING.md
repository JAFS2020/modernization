# Contributing

1. Create a branch: `feat/short-name` or `fix/short-name`.
2. Write the test first. If you change what a person can do, update the [user stories](docs/product/user-stories.md).
3. Run `dotnet format` and `dotnet test`, and in `web`: `npm run format` and `npm run e2e`.
4. Name the commit with [Conventional Commits](https://www.conventionalcommits.org): `feat: show the history of a grade`.
5. Open a pull request. One change in each.

## Done means

- The rule lives in the API or the database, not only in the screen.
- There is a test that fails without the change.
- It works on a phone and with a keyboard.
- The message to the person says what happened and what to do.
