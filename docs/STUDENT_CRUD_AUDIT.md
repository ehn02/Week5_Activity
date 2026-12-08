# SQLite CRUD audit

The repository contains no instructor-provided broken student listing. For the requested audit, the test harness reconstructs four common faulty SQL statements against a temporary database containing fictional students. It copies the database before destructive checks and restores it before retesting the corrected methods. The temporary directory is removed when tests finish.

| Broken case reproduced in isolation | Cause | Correction | Retest |
| --- | --- | --- | --- |
| SQL with `O'Brien` inserted by string concatenation fails | The apostrophe terminates the SQL string literal. | Bind the name as a text parameter. | `StudentRepository.Add` stores `O'Brien` successfully. |
| SQL with bare `abc` as year fails | A nonnumeric value is interpreted as an SQL identifier. | Use `int.TryParse` before calling the repository; bind the year as an integer. | Validation rejects `abc` before any write. |
| SQL with year `9` fails its CHECK constraint | The year is outside 1–4. | Validate the range and keep the database CHECK as a second guard. | Validation rejects `9`; a direct insert is also rejected by SQLite. |
| `UPDATE Students SET YearLevel = 2` changes two rows | No `WHERE StudentId = ?` filter. | Bind the selected primary key in the WHERE clause and check affected rows. | Corrected update changes one row; the other retains its previous year. |

The same primary-key rule is applied to deletion. The tests also verify that missing IDs affect zero rows. The GUI catches database failures and displays a generic message without exposing paths or SQL errors to the user.

Run the checks with `dotnet run --project tests/StudentRepositoryChecks/StudentRepositoryChecks.csproj`.
