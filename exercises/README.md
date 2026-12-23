# Exercises

Five bugs that real teams meet. Each one is a small patch that breaks a test. Your job is to find why.

1. Apply it: `git apply exercises/1-lost-changes.patch`
2. Run its test and read the failure.
3. Fix the code without looking at the patch.
4. Go back when you finish: `git checkout .`

| Patch                | Test                                              | Think about                                        |
| -------------------- | ------------------------------------------------- | -------------------------------------------------- |
| 1-lost-changes       | `dotnet test tests/School.Legacy.Tests`           | When does `Page_Load` run?                         |
| 2-late-answer        | `node --test legacy/grades.test.mjs`              | What does each answer remember?                    |
| 3-one-too-many       | `dotnet test tests/School.Tests`                  | What type are the limits?                          |
| 4-wrong-count        | `dotnet test tests/School.Tests`                  | What does `WHERE` do after a `LEFT JOIN`?          |
| 5-silent-loss        | `dotnet test tests/School.Tests`                  | How does the database know that you saw old data?  |

<details>
<summary>Answers</summary>

1. `Page_Load` also runs when a button sends the page back. Without `if (IsPostBack) return;` the grid is filled from the database before `Save` reads it, so it saves the old scores.
2. Answers can arrive in a different order. The closure gives each request its own number and only the latest one counts.
3. `[Range(0, 20)]` uses whole numbers and rounds 20.1 to 20. The limits have to be decimal.
4. `LEFT JOIN` keeps the rows without a match and fills them with `NULL`. A condition about them in `WHERE` removes those rows, so it counts one student for each course. The condition belongs in `ON`.
5. EF compares the original value of `Version` in the `UPDATE`. If it is the one just read, it always matches and the last teacher wins.

</details>
