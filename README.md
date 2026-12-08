# Student records and appointment demo

This .NET 10 WinForms application manages fictional student records in a local SQLite database. The **Appointments** button opens the earlier pet appointment GUI; appointments remain in memory for that session. Use fictional data only.

## Prerequisites and clean start

- Windows x64 to run the GUI; .NET 10 SDK to build from source. A self-contained publish runs without a separate .NET runtime.
- Linux with .NET 10 SDK and `libsqlite3.so.0` can run the repository checks and cross-build the Windows app. GUI behavior still needs a Windows desktop check.
- Restore of the `SQLitePCLRaw.lib.e_sqlite3` NuGet package may require internet access the first time. No account or database credentials are needed.

From the repository root:

```bash
dotnet build Week5_Activity.csproj
dotnet run --project tests/StudentRepositoryChecks/StudentRepositoryChecks.csproj
dotnet publish Week5_Activity.csproj -c Release -r win-x64 --self-contained true
```

Run `bin/Release/net10.0-windows/win-x64/publish/Week5_Activity.exe` on Windows. On first launch, `StudentRepository.Initialize()` creates `%LOCALAPPDATA%\Week5_Activity\students.db` and applies the embedded [`database/setup.sql`](database/setup.sql). The SQL script can also initialize a chosen database with `sqlite3 students.db ".read database/setup.sql"` if the SQLite CLI is installed. The app does not seed real student records.

To keep records from the Week 4 app, close it and copy `%LOCALAPPDATA%\Week4_Activity\students.db` into `%LOCALAPPDATA%\Week5_Activity\students.db` before launching Week 5. Keep the original file as a backup.

To verify a clean database manually, move your existing `students.db` to a private backup location before launching; do not include it in Git. The repository checks use a separate temporary database and delete it afterward.

## Workflow and submission evidence

Enter a name, course, and year level 1–4, then **Add**. **Refresh** reads saved rows. Select a row to load its fields, then **Update selected** or **Delete selected**. Deletion asks for confirmation. Invalid fields and missing selections are rejected. SQL is confined to `Students/StudentRepository.cs` and the SQLite wrapper, with bound parameters and primary-key targets.

- [Class documentation](docs/CLASSES.md)
- [Verification worksheet and test evidence](docs/VERIFICATION.md)
- [Defense rehearsal and challenge practice](docs/DEFENSE.md)
- [SQLite defect audit](docs/STUDENT_CRUD_AUDIT.md)

## Repository and submission

This repository began as an uncommitted local snapshot, so its history cannot prove earlier Week 1–4 contribution dates. Do not manufacture dated commits. Before submission, confirm the assigned **modality: [INSTRUCTOR ASSIGNED]**, **grouping: [INSTRUCTOR ASSIGNED]**, and **deadline: [INSTRUCTOR ASSIGNED]**. Add the instructor to the hosted repository using its access settings once the repository URL and instructor account are known. Never commit local databases, credentials, or private student data.
