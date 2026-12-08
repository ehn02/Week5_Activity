# Defense walkthrough

1. Start with a fresh `vetcare.db`. Add pet `Buddy`, owner `Mila Cruz`, species `Dog`.
2. Refresh, select Buddy, change the species to `Cat`, and update. Refresh to show the saved change.
3. Select Buddy and delete. Confirm the row disappears.
4. Leave species blank and press Add. `PetInput.TryCreate` rejects the input before `PetRepository.Add` runs.
5. Add a pet named `O'Brien`. Bound SQL parameters preserve the apostrophe.
6. Open **Appointments** and demonstrate a future visit. Appointments are separate and are not saved in `vetcare.db`.

The saved-record path is `PetForm` → `PetInput.TryCreate` → `PetRepository` → SQLite. Update and delete bind the selected `PetId` in the `WHERE` clause. Database errors appear as a generic message in the form.

## Submission fields

- Instructor modality: **[INSTRUCTOR ASSIGNED]**
- Group members and roles: **[INSTRUCTOR ASSIGNED]**
- Deadline and timezone: **[INSTRUCTOR ASSIGNED]**
- Hosted repository URL and instructor access: **[ADD AFTER CONFIGURATION]**
