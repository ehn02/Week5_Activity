# VetCare pet records and appointments

This .NET 10 WinForms app stores pet records in a local SQLite database. Each record has a pet name, owner name, and species. The **Appointments** button opens a separate visit screen; appointments are held in memory for that session. Use fictional data for demos.

## Build and run

Windows x64 is needed for the GUI. The .NET 10 SDK can build the app and run repository checks. From the repository root:

```bash
dotnet build Week5_Activity.csproj
dotnet run --project tests/PetRepositoryChecks/PetRepositoryChecks.csproj
dotnet publish Week5_Activity.csproj -c Release -r win-x64 --self-contained true
```

Run `bin/Release/net10.0-windows/win-x64/publish/Week5_Activity.exe` on Windows. On first launch, the app creates `%LOCALAPPDATA%\Week5_Activity\vetcare.db` and applies [database/setup.sql](database/setup.sql). The SQLite CLI can initialize another database with `sqlite3 vetcare.db ".read database/setup.sql"`. The app starts with no pet records.

An existing `students.db` from an earlier version is left untouched. The new pet schema uses `vetcare.db`; student rows have no automatic mapping to pet records.

## Workflow

Enter a pet name, owner name, and species, then choose **Add**. **Refresh** reloads saved pets. Select a pet to load its details, then choose **Update selected** or **Delete selected**. Deletion asks for confirmation. The repository uses bound SQL parameters and a pet ID to target updates and deletions. The **Appointments** screen remains separate from saved pet records.

- [Class documentation](docs/CLASSES.md)
- [Verification worksheet](docs/VERIFICATION.md)
- [Defense walkthrough](docs/DEFENSE.md)
- [SQLite CRUD audit](docs/PET_CRUD_AUDIT.md)

Do not commit local databases or private client information.
