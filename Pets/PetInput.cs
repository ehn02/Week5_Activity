namespace Week5_Activity.Pets;

public sealed record PetInput(string PetName, string OwnerName, string Species)
{
    public static bool TryCreate(string? pet, string? owner, string? species,
        out PetInput? input, out string error)
    {
        input = null;
        string petName = pet?.Trim() ?? "";
        string ownerName = owner?.Trim() ?? "";
        string speciesName = species?.Trim() ?? "";
        if (petName.Length is < 1 or > 100)
        {
            error = "Enter a pet name of 1 to 100 characters.";
            return false;
        }
        if (ownerName.Length is < 1 or > 100)
        {
            error = "Enter an owner name of 1 to 100 characters.";
            return false;
        }
        if (speciesName.Length is < 1 or > 50)
        {
            error = "Enter a species of 1 to 50 characters.";
            return false;
        }
        input = new PetInput(petName, ownerName, speciesName);
        error = "";
        return true;
    }
}
