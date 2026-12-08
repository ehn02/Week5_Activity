# Class documentation

| Class | Responsibility | Properties and fields (access) | Main methods (access) | Relationship |
| --- | --- | --- | --- | --- |
| `Student` | Immutable database row | `StudentId`, `FullName`, `Course`, `YearLevel` (public record properties) | Constructor and generated record methods (public) | Returned by `StudentRepository`; displayed by `StudentForm` |
| `StudentInput` | Trim and validate entered values | `FullName`, `Course`, `YearLevel` (public record properties) | `TryCreate` (public static) | Passed from `StudentForm` to `StudentRepository` |
| `StudentRepository` | Initialize schema and perform CRUD | `_databasePath` (private readonly) | Constructor, `Initialize`, `Add`, `GetAll`, `Update`, `Delete` (public) | Uses `SqliteDatabase` and `SqliteStatement`; returns `Student` |
| `StudentForm` | Student controls, feedback, and events | `_repository` and controls (private readonly) | Constructor (public); input, selection, CRUD and status helpers (private) | Calls `StudentInput` and `StudentRepository`; opens `Form1` |
| `SqliteNative` | SQLite platform interop | SQLite result constants (internal) | Native bindings (internal), library resolver (private) | Used by SQLite wrapper classes |
| `SqliteDatabase` | Open and close a SQLite connection | `_db` (private), `Handle` (internal read-only) | Constructor, `Prepare`, `Error` (internal); `Dispose` (public) | Owns `SqliteStatement` handles |
| `SqliteStatement` | Bind values, step, read columns, close statement | `_database` (private readonly), `_statement` (private) | Bind/read/step methods (internal); `Dispose` (public) | Uses `SqliteNative`; belongs to `SqliteDatabase` |
| `StudentDatabaseException` | Report database failure to application code | Inherited exception state (public read-only) | Constructor (public) | Thrown by repository/wrapper; caught by `StudentForm` |
| `Appointment` | Hold a pet visit and its state | `PetName`, `OwnerName` (public get); `AppointmentDate`, `IsCancelled` (public get, private set) | Constructor, `Reschedule`, `Cancel`, `Label`, `ToString` (public) | Base of `FollowUpAppointment`; displayed by `Form1` |
| `FollowUpAppointment` | Label follow-up visits | Inherits appointment properties | Constructor and `Label` override (public) | Inherits `Appointment` |
| `Form1` | In-memory appointment GUI | Controls (private) | Constructor (public); handlers and helpers (private) | Holds `Appointment` objects; opened by `StudentForm` |
| `Program` | Start the app | None | `Main` (private static) | Creates `StudentRepository` and `StudentForm` |

## Encapsulation decision

`AppointmentDate` and `IsCancelled` have private setters. A form must call `Reschedule` or `Cancel`; `Reschedule` refuses a past date or a canceled appointment. This keeps the rule in the class even if another UI calls it. The trade-off is that an import or repair tool cannot set those values directly and would need a deliberate factory or migration method. For students, `StudentInput.TryCreate` validates GUI input while SQLite `CHECK` constraints guard the table if another caller bypasses the form.

