namespace Week5_Activity.Pets;

public sealed class PetRepository
{
    private readonly string _databasePath;

    public PetRepository(string databasePath)
    {
        _databasePath = databasePath;
    }

    public void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_databasePath))!);
        using Stream? schema = typeof(PetRepository).Assembly.GetManifestResourceStream("Week5_Activity.database.setup.sql");
        if (schema is null) throw new PetDatabaseException("The embedded database schema is missing.");
        using var reader = new StreamReader(schema);
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare(reader.ReadToEnd());
        if (statement.Step() != SqliteNative.Done) throw db.Error();
    }

    public long Add(PetInput input)
    {
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare(
            "INSERT INTO Pets (PetName, OwnerName, Species) VALUES (?1, ?2, ?3)");
        statement.Text(1, input.PetName);
        statement.Text(2, input.OwnerName);
        statement.Text(3, input.Species);
        if (statement.Step() != SqliteNative.Done || SqliteNative.Changes(db.Handle) != 1)
            throw new PetDatabaseException("Insert did not add one row.");
        return SqliteNative.LastInsertRowId(db.Handle);
    }

    public IReadOnlyList<Pet> GetAll()
    {
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare(
            "SELECT PetId, PetName, OwnerName, Species FROM Pets ORDER BY PetId");
        var result = new List<Pet>();
        while (statement.Step() == SqliteNative.Row)
            result.Add(new Pet(statement.ColumnInt64(0), statement.ColumnText(1),
                statement.ColumnText(2), statement.ColumnText(3)));
        return result;
    }

    public bool Update(long petId, PetInput input)
    {
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare(
            "UPDATE Pets SET PetName = ?1, OwnerName = ?2, Species = ?3 WHERE PetId = ?4");
        statement.Text(1, input.PetName);
        statement.Text(2, input.OwnerName);
        statement.Text(3, input.Species);
        statement.Int64(4, petId);
        if (statement.Step() != SqliteNative.Done) throw db.Error();
        return SqliteNative.Changes(db.Handle) == 1;
    }

    public bool Delete(long petId)
    {
        using var db = new SqliteDatabase(_databasePath);
        using var statement = db.Prepare("DELETE FROM Pets WHERE PetId = ?1");
        statement.Int64(1, petId);
        if (statement.Step() != SqliteNative.Done) throw db.Error();
        return SqliteNative.Changes(db.Handle) == 1;
    }
}
