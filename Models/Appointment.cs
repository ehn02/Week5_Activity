namespace Week5_Activity.Models;

public class Appointment
{
    public string PetName { get; }
    public string OwnerName { get; }
    public DateTime AppointmentDate { get; private set; }
    public bool IsCancelled { get; private set; }

    public Appointment(string petName, string ownerName, DateTime appointmentDate)
    {
        PetName = petName;
        OwnerName = ownerName;
        AppointmentDate = appointmentDate;
    }

    public bool Reschedule(DateTime newDate)
    {
        if (IsCancelled || newDate <= DateTime.Now) return false;
        AppointmentDate = newDate;
        return true;
    }

    public void Cancel() => IsCancelled = true;

    public virtual string Label() => $"Appointment for {PetName}";

    public override string ToString() =>
        $"{Label()} | {OwnerName} | {AppointmentDate:g}" + (IsCancelled ? " | CANCELED" : "");
}
