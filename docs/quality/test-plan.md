# Test plan

| Level         | What it checks                                              | Where                          |
| ------------- | ----------------------------------------------------------- | ------------------------------ |
| Old page      | What it does today, with real postbacks                     | `tests/School.Legacy.Tests`    |
| Old script    | Closures and late answers                                   | `legacy/grades.test.mjs`       |
| API and data  | Every rule against a real SQL Server, never a fake one      | `tests/School.Tests`           |
| Report        | Same rows, at least ten times fewer reads                   | `ReportTests`                  |
| Gateway       | Each address reaches its system and can go back             | `GatewayTests`                 |
| Contract      | C#, OpenAPI and TypeScript say the same                     | `ContractTests`, `types:check` |
| Web rules     | The stand-in of the public page follows the API             | `web/src/school`               |
| Browser       | Journeys on desktop and mobile                              | `web/e2e`                      |
| Accessibility | WCAG 2.2 AA with axe, with the curtain in three places      | `web/e2e`                      |
| Speed         | Lighthouse, 90 or more in every category                    | `web/scripts/lighthouse.mjs`   |

## Results

Measured on 22 December 2026:

| Report               | Logical reads | Time, best of five |
| -------------------- | ------------- | ------------------ |
| Old, on the old tables | 47,827      | About 1,000 ms     |
| New                  | 1,695         | About 70 ms        |

Lighthouse, on a simulated phone: performance 92, accessibility 100, best practices 100, SEO 100.

The weight of the old page was measured with Mono. Windows writes the ViewState in another way, so its job prints its own numbers.

## Not covered

Safari and Firefox are not in the automatic tests. Automatic tools find only part of the accessibility problems: a person with a screen reader should also try it.
