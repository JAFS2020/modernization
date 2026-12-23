# User stories

Each story names the test that proves it. If the test disappears, the build fails.

## 1. Change a grade without waiting

As a teacher, I want to change one score without loading the page again.

- Proof: `Changing_one_score_moves_less_than_a_kilobyte`
- Proof: `the new page saves one score and the old one shows it`

## 2. Never lose a grade

As a teacher, I want to know if someone saved before me.

- Given two teachers with the same page open, when the second one saves, then nothing is overwritten and the current score is shown.
- Proof: `Two_teachers_cannot_erase_each_other`
- Proof: `The_new_screen_notices_a_change_made_in_the_old_one`

## 3. Save a class together

As a teacher, I want all my changes to be saved or none, so I never have to guess.

- Proof: `Saves_all_the_scores_or_none`

## 4. Only real scores

As a director, I want scores from 0 to 20.

- Proof: `Scores_outside_the_scale_are_rejected`
- Proof: `Rejects_a_score_above_twenty_and_saves_nothing`

## 5. Only my course

As a director, I want a request for one course to be unable to change another.

- Proof: `A_teacher_cannot_reach_students_of_another_course`

## 6. A report at once

As a director, I want the report of the term without waiting.

- Proof: `The_new_report_gives_the_same_answer`
- Proof: `The_new_report_reads_at_least_ten_times_less`

## 7. Change without stopping

As a director, I want to move one screen, and go back, while the school works.

- Proof: `Each_screen_reaches_its_system`
- Proof: `A_moved_screen_can_go_back`

## 8. On any device

As a teacher, I want to use it on a phone, with a keyboard or translated by my browser.

- Proof: `meets WCAG 2.2 AA and fits with the curtain at`
- Proof: `it works after the browser translates the page`
