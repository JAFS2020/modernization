# Runbook

## Publish

Push to `main`. GitHub Actions tests both systems and publishes the page only if everything passes.

## Go back

1. Page: in **Actions**, open the last good run and choose **Re-run all jobs**.
2. A screen in production: change its `ClusterId` to `old` in the gateway. It does not need a restart.

## Failures

| Symptom                                  | Do                                                                  |
| ---------------------------------------- | ------------------------------------------------------------------- |
| `The_published_contract` fails           | If the change is intended: `UPDATE_DOCS=1 dotnet test`              |
| `types:check` fails                      | `npm run types` in `web`, and fix what TypeScript shows             |
| `Run the tests with UPDATE_DOCS=1`       | A file in `web/measured` is missing. Do what it says                |
| Restore stops with `NU1901` to `NU1904`  | Update that package. Do not silence the warning                     |
| SQL Server does not start in the tests   | It needs 2 GB of memory                                             |

## Cost

Zero. SQL Server Developer is free for tests, and Pages and Actions are free for public repositories.
