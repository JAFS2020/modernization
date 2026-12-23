# Threat model

| Threat (STRIDE)        | Attack                                      | Defense                                                | Proof                                               |
| ---------------------- | ------------------------------------------- | ------------------------------------------------------ | --------------------------------------------------- |
| Spoofing               | A form sent from another site               | Old page: secret in a cookie and in the signed ViewState | `A_form_of_one_person_is_useless_to_another`      |
| Spoofing               | Another site shows the old page in a frame  | It refuses to be framed, and its cookie needs HTTPS    | `The_page_cannot_be_framed_and_its_cookie_only_travels_encrypted` |
| Tampering              | Edit the ViewState                          | It is signed                                           | `A_changed_viewstate_is_rejected`                   |
| Tampering              | Change a student of another course          | The course is part of every query                      | `A_teacher_cannot_reach_students_of_another_course` |
| Tampering              | SQL in a parameter                          | Parameters in EF, ADO.NET and the procedure            | `A_strange_term_is_only_a_term_without_courses`     |
| Repudiation            | "I did not change it"                       | Pending: history of changes, number 9 in the backlog   |                                                     |
| Information disclosure | Details in an error                         | Problem details without internals                      | `Bad_requests_never_break_the_api`                  |
| Denial of service      | A request with thousands of changes         | 64 KB and 200 changes at most                          |                                                     |
| Elevation of privilege | Use the API without a login                 | It refuses to start outside development                |                                                     |

The public page has no server, account or real data. Its content policy only allows its own scripts, each one by its hash.

The accepted risks are in [SECURITY.md](../../SECURITY.md).
