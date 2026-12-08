# VetCare SQLite CRUD audit

The pet repository binds all entered values as parameters. A pet named `O'Brien` is saved and read by the repository checks. Updates and deletions include `WHERE PetId = ?`, and the checks confirm another pet remains unchanged. Missing IDs change no rows.

The form validates pet name, owner name, and species lengths. SQLite `CHECK` constraints reject invalid rows from direct callers; the repository check inserts an empty species directly and confirms SQLite rejects it. Database failures are shown to users through a generic message.

Run `dotnet run --project tests/PetRepositoryChecks/PetRepositoryChecks.csproj` to repeat the checks in a disposable database.
