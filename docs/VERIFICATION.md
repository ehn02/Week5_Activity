# VetCare verification worksheet

The automated checks run against a temporary SQLite database and remove it afterward. See [TEST_RUN.txt](TEST_RUN.txt) for the latest output.

| Test | Result |
| --- | --- |
| .NET build | Passed with no warnings or errors on Linux (.NET 10 SDK) |
| New database and repeat setup | Passed |
| Add, read, and reopen saved pets | Passed |
| Trim, blank, and length validation | Passed |
| Targeted update and delete | Passed |
| Missing update and delete IDs | Passed |
| Direct SQLite constraint rejection | Passed |
| Database connection error | Passed |
| Windows pet-record GUI workflow | Pending desktop verification |
| Windows appointment GUI workflow | Pending desktop verification |

On Windows, add a fictional pet, refresh, update it, delete it, and check the confirmation. Try blank fields and no selection. Open **Appointments** and check its add, reschedule, cancel, and remove controls. Record screenshots or observed results before submission.
