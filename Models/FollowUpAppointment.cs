namespace Week5_Activity.Models;

public sealed class FollowUpAppointment : Appointment
{
    public FollowUpAppointment(string petName, string ownerName, DateTime appointmentDate)
        : base(petName, ownerName, appointmentDate) { }

    public override string Label() => $"Follow-up appointment for {PetName}";
}
