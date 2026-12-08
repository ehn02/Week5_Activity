# Week 5 verification worksheet

Run on 2026-12-08 in the repository workspace with .NET SDK 10.0.404 on Linux. The repository checks created a new temporary SQLite database and removed it afterward. Exact console results are in [TEST_RUN.txt](TEST_RUN.txt). `Pass` means the stated result was observed in a command run; `Pending` means the Windows GUI or instructor submission step still needs direct verification. Building a Windows executable does not verify GUI interaction.

| Test / task | Expected | Actual | Pass / fail | Evidence |
| --- | --- | --- | --- | --- |
| Debug build | Compiles without errors | 0 warnings, 0 errors | Pass | [BUILD_RUN.txt](BUILD_RUN.txt) |
| Windows x64 publish | Self-contained executable generated | Publish completed; `bin/Release/net10.0-windows/win-x64/publish/Week5_Activity.exe` exists | Pass | [PUBLISH_RUN.txt](PUBLISH_RUN.txt) |
| Clean database and repeated setup | Empty table, setup can run again | Both checks printed PASS | Pass | `TEST_RUN.txt`: setup checks |
| Add and read | Two fictional students stored and returned | Both add/read checks printed PASS; reopened repository found two rows | Pass | `TEST_RUN.txt`: apostrophe, upper boundary, reopened repository |
| Saved data after reopening | New repository instance reads the same database | New instance returned both previously added rows | Pass | [TEST_RUN.txt](TEST_RUN.txt): `reopened repository reads persisted rows` |
| Update selected ID | Only selected record changes | Target changed; other row retained year 4 | Pass | `TEST_RUN.txt`: update selected ID |
| Delete selected ID | Only selected record removed | Target removed; other row remained | Pass | `TEST_RUN.txt`: delete selected ID |
| Missing update/delete target | No unintended row changes | Both methods returned false | Pass | `TEST_RUN.txt`: missing update/delete |
| Year boundaries | 1 and 4 accepted; 0, 5, 9 rejected | All boundary checks printed PASS | Pass | `TEST_RUN.txt`: lower/upper boundary, year 0/5/9 |
| Length boundaries | 100-char name and 20-char course accepted by validation; longer rejected | Both validation checks printed PASS; maximum-length values were not inserted | Pass | [TEST_RUN.txt](TEST_RUN.txt): maximum/overlong fields |
| Blank input | Blank name, course, or year rejected | Three checks printed PASS; blank year left row count at two | Pass | `TEST_RUN.txt`: blank checks |
| Invalid type | `abc` year rejected before write | Nonnumeric check printed PASS | Pass | `TEST_RUN.txt`: nonnumeric year |
| Apostrophe | `O'Brien` stored without SQL breakage | Parameterized add printed PASS; unsafe example failed as expected | Pass | `TEST_RUN.txt`: apostrophe and unsafe concatenation |
| SQL defect reproduction and retest | Faulty SQL is isolated, backup restored, corrected update targets one row | Unsafe update changed two rows; backup restoration and targeted update passed | Pass | [TEST_RUN.txt](TEST_RUN.txt): `isolated unsafe update`, `backup restored`, `update selected ID`; [STUDENT_CRUD_AUDIT.md](STUDENT_CRUD_AUDIT.md) |
| Database constraint | Direct invalid year cannot enter table | SQLite rejected year 9; row count unchanged | Pass | `TEST_RUN.txt`: database CHECK |
| Database failure | Failed connection reported as database exception | Existing directory used as DB path caused expected exception | Pass | `TEST_RUN.txt`: connection failure |
| Student GUI launch and first-run database | Form opens and creates the local database | Not run on a Windows desktop in this environment | Pending | Windows screenshot of empty form and local database location |
| Carry forward Week 4 student data | Copied database opens in Week 5 with existing rows | Copy and Windows launch were not performed here | Pending | Follow [README.md](../README.md) migration steps; record row count before and after |
| Student GUI Add, Refresh, select, Update, Delete | Buttons save, reload, select, change, and remove the intended record | Repository operations passed; button behavior was not observed | Pending | Run [DEFENSE.md](DEFENSE.md) walkthrough; attach screenshots or recording |
| Student GUI invalid input and missing selection | Friendly feedback; no unintended write | Validation passed in repository checks; message boxes were not observed | Pending | Windows screenshots for `abc` year and no selection |
| Student GUI deletion confirmation | No keeps row; Yes removes it | Confirmation interaction was not observed | Pending | Windows screenshots or recording of both choices |
| Student GUI database failure message | Friendly message with no path or SQL details | Repository exception path passed; desktop display not observed | Pending | [StudentForm.cs](../Students/StudentForm.cs) `ShowDatabaseFailure`; verify on Windows |
| Appointment GUI launch and add | Appointments window opens; valid visit appears in list | Not run on a Windows desktop in this environment | Pending | Windows screenshot or recording; [WIREFRAME.md](WIREFRAME.md) |
| Appointment GUI validation and follow-up | Missing names and past time rejected; follow-up label shown | GUI interaction was not observed | Pending | Windows screenshots or recording of each case |
| Appointment GUI missing selection | Action is blocked with friendly message | GUI interaction was not observed | Pending | Windows screenshot of an action with no selected visit |
| Appointment GUI reschedule | Selected active visit changes to the chosen future time; canceled visit cannot change | GUI interaction was not observed | Pending | Windows screenshots or recording before and after each action |
| Appointment GUI cancel and remove | Confirmation No preserves visit; Yes cancels or removes it with status feedback | GUI interaction was not observed | Pending | Windows screenshots or recording of each No/Yes outcome |
| Appointment session scope | Visits remain in memory for the session | Restart behavior was not observed | Pending | Windows recording showing list after restart; [README.md](../README.md) |
| Documentation artifacts | Class, audit, wireframe, and defense materials exist | All four documents are present in `docs/` | Pass | [CLASSES.md](CLASSES.md), [AUDIT.md](AUDIT.md), [WIREFRAME.md](WIREFRAME.md), [DEFENSE.md](DEFENSE.md) |
| Git history and instructor access | Honest contribution log; instructor can open hosted repository | This workspace is not a Git repository; instructor account/URL unspecified | Pending | `git status` returned “not a git repository”; fill submission fields in [DEFENSE.md](DEFENSE.md) |
| Instructor submission details | Modality, grouping, and deadline recorded | Fields still say `[INSTRUCTOR ASSIGNED]` | Pending | [DEFENSE.md](DEFENSE.md) submission fields |

## Defects and retests

| Defect / risk | Correction | Retest result |
| --- | --- | --- |
| Reconstructed concatenated SQL breaks on `O'Brien` and bare `abc` | Validate input and bind SQL values | Safe add stored apostrophe; nonnumeric year rejected; PASS |
| Reconstructed update without a `WHERE` clause changes both rows | Bind selected `StudentId` in `WHERE` and check changed row count | Only selected row changed; PASS |
| Out-of-range year can reach a database write from an unsafe caller | Validate 1–4 in `StudentInput` and enforce SQLite `CHECK` | Both validation and direct constraint checks passed |
| Raw SQLite error details were shown in the GUI | Replace with a generic recovery message | Compiles; GUI observation pending |

## Manual completion before submission

The automated command completed with **25 checks passed**. These checks exercise repository and input logic; they do not drive WinForms controls. On Windows, run the successful and rejected workflows in [DEFENSE.md](DEFENSE.md), enter actual observed results above, and attach screenshot(s) or a short recording in the submission location. Fill in the assigned modality, group, and deadline. Set a hosted Git remote and grant instructor access using the host's repository settings; never put credentials in this file.
