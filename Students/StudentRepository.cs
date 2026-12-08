namespace Week5_Activity.Students;

public sealed class StudentRepository
{
    private readonly string _databasePath;

    public StudentRepository(string databasePath)
    {
        _databasePath = databasePath;
    }

    public void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_databasePath))!);
        using Stream? schema = typeof(StudentRepository).Assembly.GetManifestResourceStream("Week5_Activity.database.setup.sql");
        if (schema is null) throw new StudentDatabaseException("The embedded database schema is missing.");
        using var reader = new StreamReader(schema);
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare(reader.ReadToEnd());
        if (statement.Step() != SqliteNative.Done) throw db.Error();
    }

    public long Add(StudentInput input)
    {
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare(
            "INSERT INTO Students (FullName, Course, YearLevel) VALUES (?1, ?2, ?3)");
        statement.Text(1, input.FullName);
        statement.Text(2, input.Course);
        statement.Int(3, input.YearLevel);
        if (statement.Step() != SqliteNative.Done || SqliteNative.Changes(db.Handle) != 1)
            throw new StudentDatabaseException("Insert did not add one row.");
        return SqliteNative.LastInsertRowId(db.Handle);
    }

    public IReadOnlyList<Student> GetAll()
    {
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare(
            "SELECT StudentId, FullName, Course, YearLevel FROM Students ORDER BY StudentId");
        var result = new List<Student>();
        while (statement.Step() == SqliteNative.Row)
            result.Add(new Student(statement.ColumnInt64(0), statement.ColumnText(1),
                statement.ColumnText(2), statement.ColumnInt(3)));
        return result;
    }

    public bool Update(long studentId, StudentInput input)
    {
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare(
            "UPDATE Students SET FullName = ?1, Course = ?2, YearLevel = ?3 WHERE StudentId = ?4");
        statement.Text(1, input.FullName);
        statement.Text(2, input.Course);
        statement.Int(3, input.YearLevel);
        statement.Int64(4, studentId);
        if (statement.Step() != SqliteNative.Done) throw db.Error();
        return SqliteNative.Changes(db.Handle) == 1;
    }

    public bool Delete(long studentId)
    {
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare("DELETE FROM Students WHERE StudentId = ?1");
        statement.Int64(1, studentId);
        if (statement.Step() != SqliteNative.Done) throw db.Error();
        return SqliteNative.Changes(db.Handle) == 1;
    }
}
