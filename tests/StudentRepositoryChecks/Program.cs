using Week5_Activity.Students;

string root = Path.Combine(Path.GetTempPath(), "week5-students-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
string databasePath = Path.Combine(root, "students.db");
var repository = new StudentRepository(databasePath);
int passed = 0;

void Check(string name, bool condition)
{
    if (!condition) throw new Exception("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
    passed++;
}

StudentInput Valid(string name, int year) =>
    StudentInput.TryCreate(name, "BSIT", year.ToString(), out StudentInput? input, out _)
        ? input! : throw new Exception("Could not prepare valid input.");

bool Invalid(string name, string course, string year) =>
    !StudentInput.TryCreate(name, course, year, out _, out _);

try
{
    repository.Initialize();
    Check("setup and empty GetAll", repository.GetAll().Count == 0);
    repository.Initialize();
    Check("repeated setup keeps one usable table", repository.GetAll().Count == 0);
    long idOne = repository.Add(Valid("O'Brien", 1));
    Check("apostrophe add and lower boundary", repository.GetAll().Single().FullName == "O'Brien");
    long idTwo = repository.Add(Valid("Mila Cruz", 4));
    Check("upper boundary and GetAll", repository.GetAll().Count == 2 &&
        repository.GetAll().Single(s => s.StudentId == idTwo).YearLevel == 4);
    Check("blank name rejected", Invalid(" ", "BSIT", "2"));
    Check("blank course rejected", Invalid("Mila Cruz", " ", "2"));
    Check("nonnumeric year rejected", Invalid("Mila Cruz", "BSIT", "abc"));
    Check("year 0 rejected", Invalid("Mila Cruz", "BSIT", "0"));
    Check("year 5 rejected", Invalid("Mila Cruz", "BSIT", "5"));
    Check("year 9 rejected", Invalid("Mila Cruz", "BSIT", "9"));
    Check("overlong fields rejected", Invalid(new string('A', 101), "BSIT", "2") &&
        Invalid("Mila Cruz", new string('B', 21), "2"));
    Check("blank year rejected without writing", Invalid("Mila Cruz", "BSIT", " ") &&
        repository.GetAll().Count == 2);
    Check("maximum field lengths accepted", StudentInput.TryCreate(new string('A', 100),
        new string('B', 20), "4", out _, out _));
    Check("reopened repository reads persisted rows", new StudentRepository(databasePath).GetAll().Count == 2);

    string backupPath = Path.Combine(root, "students.backup.db");
    File.Copy(databasePath, backupPath);
    bool apostropheBrokeUnsafeInsert = false;
    try
    {
        using var db = new SqliteDatabase(databasePath);
        using var statement = db.Prepare("INSERT INTO Students (FullName, Course, YearLevel) VALUES ('O'Brien', 'BSIT', 2)");
        statement.Step();
    }
    catch (StudentDatabaseException) { apostropheBrokeUnsafeInsert = true; }
    Check("unsafe concatenation breaks apostrophe input", apostropheBrokeUnsafeInsert);

    bool nonnumericBrokeUnsafeInsert = false;
    try
    {
        using var db = new SqliteDatabase(databasePath);
        using var statement = db.Prepare("INSERT INTO Students (FullName, Course, YearLevel) VALUES ('Test', 'BSIT', abc)");
        statement.Step();
    }
    catch (StudentDatabaseException) { nonnumericBrokeUnsafeInsert = true; }
    Check("unsafe SQL fails on nonnumeric year", nonnumericBrokeUnsafeInsert);

    bool rangeBrokeUnsafeInsert = false;
    try
    {
        using var db = new SqliteDatabase(databasePath);
        using var statement = db.Prepare("INSERT INTO Students (FullName, Course, YearLevel) VALUES ('Test', 'BSIT', 9)");
        statement.Step();
    }
    catch (StudentDatabaseException) { rangeBrokeUnsafeInsert = true; }
    Check("unsafe SQL hits CHECK for year 9", rangeBrokeUnsafeInsert);

    using (var db = new SqliteDatabase(databasePath))
    using (var statement = db.Prepare("UPDATE Students SET YearLevel = 2"))
    {
        Check("isolated unsafe update reproduced", statement.Step() == SqliteNative.Done &&
            SqliteNative.Changes(db.Handle) == 2);
    }
    File.Copy(backupPath, databasePath, true);
    Check("backup restored before retest", repository.GetAll().Single(s => s.StudentId == idOne).YearLevel == 1 &&
        repository.GetAll().Single(s => s.StudentId == idTwo).YearLevel == 4);

    Check("update selected ID", repository.Update(idOne, Valid("O'Brien Jr.", 3)) &&
        repository.GetAll().Single(s => s.StudentId == idOne).YearLevel == 3 &&
        repository.GetAll().Single(s => s.StudentId == idTwo).YearLevel == 4);
    Check("missing update affects zero", !repository.Update(99999, Valid("Nobody", 2)));
    Check("delete selected ID", repository.Delete(idOne) &&
        repository.GetAll().Count == 1 && repository.GetAll()[0].StudentId == idTwo);
    Check("missing delete affects zero", !repository.Delete(99999));

    bool constraintRejected = false;
    try
    {
        using var db = new SqliteDatabase(databasePath);
        using var statement = db.Prepare("INSERT INTO Students (FullName, Course, YearLevel) VALUES ('Test', 'BSIT', 9)");
        statement.Step();
    }
    catch (StudentDatabaseException) { constraintRejected = true; }
    Check("database CHECK rejects year 9", constraintRejected && repository.GetAll().Count == 1);

    bool connectionFailed = false;
    string blockedPath = Path.Combine(root, "existing-directory");
    Directory.CreateDirectory(blockedPath);
    try { new StudentRepository(blockedPath).Initialize(); }
    catch (StudentDatabaseException) { connectionFailed = true; }
    Check("connection failure reports database exception", connectionFailed);

    Console.WriteLine($"{passed} checks passed. Temporary database is removed after the run.");
}
finally
{
    Directory.Delete(root, true);
}
