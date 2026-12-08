# Defense rehearsal

## Walkthrough

1. **User problem:** A staff member needs to maintain a small local list of fictional students, correct mistakes, and remove obsolete rows without typing SQL.
2. **Successful workflow:** Start with a fresh database. Add `Mila Cruz`, `BSIT`, year `1`; refresh and select her row; update year to `2`; refresh and show the persisted value; confirm deletion and refresh to show the row gone.
3. **Rejected input:** Enter `abc` as the year and press Add. `StudentInput.TryCreate` rejects it before `StudentRepository.Add` runs. An apostrophe in `O'Brien` is stored safely through a bound SQL parameter.
4. **Trace:** `StudentForm` event handler → `ReadInput` → `StudentInput.TryCreate` → `StudentRepository` → `SqliteStatement` → local SQLite file. For update/delete, selection supplies the numeric `StudentId` in `WHERE`.
5. **Evidence:** Show the local Git log, `docs/VERIFICATION.md`, and the console test output. State that the repository began without commits; do not claim historical Week 1–4 commit dates. Demonstrate the GUI on Windows and record its result in the worksheet.

## Unfamiliar-class challenge

Public mutable fields let callers assign invalid state without validation. Prefer private fields, read-only properties, and methods that enforce rules. Import or serialization may need dedicated methods.

Concatenated SQL lets an apostrophe break syntax and crafted input alter the query. Use placeholders and bound parameters. Keep SQL in the repository, check the selected primary key, verify affected rows, and handle database failures without displaying raw SQL or filesystem paths. Isolated faulty SQL examples and retests are in `docs/STUDENT_CRUD_AUDIT.md`.

## Architecture choice exercise

Scenario: one registrar uses a reception PC with occasional offline operation. A **desktop GUI with local SQLite** works offline and needs no server. Its limits are device-bound records and manual backup. If several offices must edit shared records concurrently, a **web app with a network database** provides shared access and centralized backup, at the cost of hosting, authentication, network dependence, and more maintenance. Choose based on users, connectivity, sharing, and maintenance capacity.

## Submission fields

- Instructor modality: **[INSTRUCTOR ASSIGNED]**
- Group members and roles: **[INSTRUCTOR ASSIGNED]**
- Deadline and timezone: **[INSTRUCTOR ASSIGNED]**
- Hosted repository URL and instructor access: **[ADD AFTER CONFIGURATION]**
