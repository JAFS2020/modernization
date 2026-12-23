# Requirements

## For everyone

Teachers record grades in a system from 2009. It works, but it is slow, it does not fit on a phone, and sometimes a grade disappears when two teachers work on the same course. We will replace it one screen at a time. The school never stops, and we can go back at any moment.

We will know it worked when:

1. A teacher changes a grade on a phone without waiting for the page.
2. No grade is lost when two people save.
3. The report of the term opens at once.
4. Nobody has to learn a new address.

What we will not do now: change the grading rules, move old terms to another place, or replace the login.

## For the technical team

| Requirement                       | Measure                                                       |
| --------------------------------- | ------------------------------------------------------------- |
| The same behavior                 | The tests that describe the old page exist before the new one |
| Both systems on the same database | The changes to the tables only add. The old system still runs |
| A grade is never overwritten      | Optimistic concurrency with `rowversion`. Conflict is `409`   |
| A faster report                   | At least ten times fewer logical reads, same rows             |
| A light screen                    | Less than 1 KB to change a score                              |
| Accessible                        | WCAG 2.2 AA with no detectable faults                         |
| Fast page                         | Lighthouse 90 or more in every category                       |
| One contract                      | TypeScript types generated from the C# types                  |
| A way back                        | One line in the gateway returns a screen to the old system    |
