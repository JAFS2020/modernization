# Migration plan

The pattern is known as strangler fig: the new system grows around the old one until nothing is left to replace.

| Step                                                     | How we know it is safe                              | How we go back                 |
| -------------------------------------------------------- | --------------------------------------------------- | ------------------------------ |
| 1. Write tests of what the old page does                 | They pass on the old page                           | Nothing changed                |
| 2. Put the gateway in front, sending everything to the old | The same tests pass through it                    | Remove the gateway             |
| 3. Add keys, indexes and `Version` to the tables         | `The_old_system_works_on_the_new_tables`  | `Down` of the migration        |
| 4. Move the gradebook to the new system                  | Conflicts between both systems are detected         | One line in the gateway        |
| 5. Wait one term                                         | No return to the old page                           | The same line                  |
| 6. Turn off the old page                                 | No requests reach it                                | Its code stays in the history  |

Steps 1, 3 and 4 have tests here. Step 2 is tested with small stand-in systems. Steps 5 and 6 need a real school.

## What can go wrong

- **The table has repeated rows.** The unique index stops the migration instead of hiding the problem. It happened with the first sample data of this project.
- **Adding the clustered key takes long.** It rewrites the table, so it runs at night. The enterprise edition can do it online.
- **The old page overwrites the new one.** The old system does not check versions. While both live, a teacher should use only one for each course.
