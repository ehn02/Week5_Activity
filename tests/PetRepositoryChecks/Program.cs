using Week5_Activity.Pets;

string root = Path.Combine(Path.GetTempPath(), "vetcare-pets-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
string databasePath = Path.Combine(root, "vetcare.db");
var repository = new PetRepository(databasePath);
int passed = 0;

void Check(string name, bool condition)
{
    if (!condition) throw new Exception("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
    passed++;
}

PetInput Valid(string pet, string owner, string species) =>
    PetInput.TryCreate(pet, owner, species, out PetInput? input, out _)
        ? input! : throw new Exception("Could not prepare valid input.");

bool Invalid(string pet, string owner, string species) =>
    !PetInput.TryCreate(pet, owner, species, out _, out _);

try
{
    repository.Initialize();
    Check("new database starts empty", repository.GetAll().Count == 0);
    repository.Initialize();
    Check("setup is repeatable", repository.GetAll().Count == 0);

    long idOne = repository.Add(Valid("O'Brien", "Mila Cruz", "Cat"));
    long idTwo = repository.Add(Valid("Buddy", "Leo Santos", "Dog"));
    Check("add and read pet details", repository.GetAll().Count == 2 &&
        repository.GetAll().Single(p => p.PetId == idOne).PetName == "O'Brien" &&
        repository.GetAll().Single(p => p.PetId == idTwo).OwnerName == "Leo Santos");
    Check("reopened repository reads saved pets", new PetRepository(databasePath).GetAll().Count == 2);
    Check("fields are trimmed", Valid(" Buddy ", " Leo Santos ", " Dog ") ==
        new PetInput("Buddy", "Leo Santos", "Dog"));
    Check("blank fields rejected", Invalid(" ", "Mila", "Cat") &&
        Invalid("Buddy", " ", "Dog") && Invalid("Buddy", "Leo", " "));
    Check("overlong fields rejected", Invalid(new string('P', 101), "Mila", "Cat") &&
        Invalid("Buddy", new string('O', 101), "Dog") &&
        Invalid("Buddy", "Leo", new string('S', 51)));
    Check("maximum lengths accepted", PetInput.TryCreate(new string('P', 100),
        new string('O', 100), new string('S', 50), out _, out _));

    Check("update targets one pet", repository.Update(idOne, Valid("O'Brien", "Mila Cruz", "Rabbit")) &&
        repository.GetAll().Single(p => p.PetId == idOne).Species == "Rabbit" &&
        repository.GetAll().Single(p => p.PetId == idTwo).Species == "Dog");
    Check("missing update changes no row", !repository.Update(99999, Valid("Unknown", "Nobody", "Cat")));
    Check("delete targets one pet", repository.Delete(idOne) &&
        repository.GetAll().Count == 1 && repository.GetAll()[0].PetId == idTwo);
    Check("missing delete changes no row", !repository.Delete(99999));

    bool constraintRejected = false;
    try
    {
        using var db = new SqliteDatabase(databasePath);
        using var statement = db.Prepare("INSERT INTO Pets (PetName, OwnerName, Species) VALUES ('Test', 'Owner', '')");
        statement.Step();
    }
    catch (PetDatabaseException) { constraintRejected = true; }
    Check("database rejects blank species", constraintRejected && repository.GetAll().Count == 1);

    bool connectionFailed = false;
    string blockedPath = Path.Combine(root, "existing-directory");
    Directory.CreateDirectory(blockedPath);
    try { new PetRepository(blockedPath).Initialize(); }
    catch (PetDatabaseException) { connectionFailed = true; }
    Check("connection failure reports database exception", connectionFailed);

    Console.WriteLine($"{passed} checks passed. Temporary database is removed after the run.");
}
finally
{
    Directory.Delete(root, true);
}
