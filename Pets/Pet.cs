namespace Week5_Activity.Pets;

public sealed record Pet(long PetId, string PetName, string OwnerName, string Species)
{
    public string DisplayName => $"{PetName} ({Species}) — {OwnerName}";
}
