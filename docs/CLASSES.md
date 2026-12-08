# Class documentation

| Class | Responsibility | Main data and methods | Relationship |
| --- | --- | --- | --- |
| `Pet` | Immutable saved pet row | `PetId`, `PetName`, `OwnerName`, `Species`, `DisplayName` | Returned by `PetRepository`; shown in `PetForm` |
| `PetInput` | Trim and validate entered details | `TryCreate` | Passed from `PetForm` to `PetRepository` |
| `PetRepository` | Create the table and perform CRUD | `Initialize`, `Add`, `GetAll`, `Update`, `Delete` | Uses the SQLite wrappers and returns `Pet` rows |
| `PetForm` | Pet controls and feedback | Input, selection, and CRUD handlers | Opens the appointment form |
| `SqliteNative`, `SqliteDatabase`, `SqliteStatement` | Bind parameters and manage SQLite handles | Native calls, `Prepare`, `Step`, column readers, `Dispose` | Used by `PetRepository` |
| `PetDatabaseException` | Report database errors to app code | Exception message | Caught by `PetForm` |
| `Appointment` | Hold a visit and state | `PetName`, `OwnerName`, `AppointmentDate`, `IsCancelled`, `Reschedule`, `Cancel` | Base of `FollowUpAppointment` |
| `FollowUpAppointment` | Label follow-up visits | `Label` override | Inherits `Appointment` |
| `Form1` | In-memory appointment screen | Event handlers | Opened by `PetForm` |
| `Program` | Start the app | `Main` | Creates `PetRepository` and `PetForm` |

`PetInput.TryCreate` checks the three text fields before a write. SQLite `CHECK` constraints guard the table when another caller bypasses the form. `AppointmentDate` and `IsCancelled` have private setters; appointment changes go through `Reschedule` and `Cancel`.
