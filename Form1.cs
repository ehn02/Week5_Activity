using Week5_Activity.Models;

namespace Week5_Activity;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        dtpAppointment.MinDate = DateTime.Today;
        dtpAppointment.Value = DateTime.Now.AddDays(1);
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        string pet = txtPetName.Text.Trim();
        string owner = txtOwnerName.Text.Trim();
        if (pet.Length == 0 || owner.Length == 0)
        {
            MessageBox.Show(this, "Enter both a pet name and an owner name.", "Missing information",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            (pet.Length == 0 ? txtPetName : txtOwnerName).Focus();
            return;
        }
        if (!IsFutureDate()) return;

        Appointment appointment = chkFollowUp.Checked
            ? new FollowUpAppointment(pet, owner, dtpAppointment.Value)
            : new Appointment(pet, owner, dtpAppointment.Value);
        lstAppointments.Items.Add(appointment);
        lstAppointments.SelectedItem = appointment;
        txtPetName.Clear();
        txtOwnerName.Clear();
        chkFollowUp.Checked = false;
        txtPetName.Focus();
        lblStatus.Text = $"Added appointment for {pet}.";
    }

    private void btnReschedule_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelection(out Appointment? appointment)) return;
        if (appointment!.IsCancelled)
        {
            MessageBox.Show(this, "A canceled appointment cannot be rescheduled.", "Appointment canceled",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!IsFutureDate()) return;
        if (!appointment.Reschedule(dtpAppointment.Value)) return;
        RefreshSelection();
        lblStatus.Text = $"Rescheduled appointment for {appointment.PetName}.";
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelection(out Appointment? appointment)) return;
        if (appointment!.IsCancelled)
        {
            MessageBox.Show(this, "This appointment is already canceled.", "Appointment canceled",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show(this, $"Cancel the appointment for {appointment.PetName}?",
                "Confirm cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            lblStatus.Text = "Cancellation kept the appointment.";
            return;
        }
        appointment.Cancel();
        RefreshSelection();
        lblStatus.Text = $"Canceled appointment for {appointment.PetName}.";
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelection(out Appointment? appointment)) return;
        if (MessageBox.Show(this, $"Remove the appointment for {appointment!.PetName} from the list?",
                "Confirm removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            lblStatus.Text = "Removal canceled; appointment kept.";
            return;
        }
        lstAppointments.Items.Remove(appointment);
        lblStatus.Text = $"Removed appointment for {appointment.PetName}.";
    }

    private bool TryGetSelection(out Appointment? appointment)
    {
        appointment = lstAppointments.SelectedItem as Appointment;
        if (appointment != null) return true;
        MessageBox.Show(this, "Select an appointment first.", "No appointment selected",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        lstAppointments.Focus();
        return false;
    }

    private bool IsFutureDate()
    {
        if (dtpAppointment.Value > DateTime.Now) return true;
        MessageBox.Show(this, "Choose a future date and time.", "Invalid date",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        dtpAppointment.Focus();
        return false;
    }

    private void RefreshSelection()
    {
        int index = lstAppointments.SelectedIndex;
        lstAppointments.Items[index] = lstAppointments.Items[index];
        lstAppointments.SelectedIndex = index;
    }
}
