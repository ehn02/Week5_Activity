using System.Drawing;
using System.Windows.Forms;

namespace Week5_Activity.Pets;

public sealed class PetForm : Form
{
    private readonly PetRepository _repository;
    private readonly TextBox txtPetName = new() { Name = "txtPetName", TabIndex = 0, MaxLength = 100 };
    private readonly TextBox txtOwnerName = new() { Name = "txtOwnerName", TabIndex = 1, MaxLength = 100 };
    private readonly TextBox txtSpecies = new() { Name = "txtSpecies", TabIndex = 2, MaxLength = 50 };
    private readonly ListBox lstPets = new() { Name = "lstPets", TabIndex = 3 };
    private readonly Label lblStatus = new() { Name = "lblStatus", Text = "Ready." };
    private readonly Button btnAdd = new() { Name = "btnAdd", Text = "Add", TabIndex = 4 };
    private readonly Button btnGetAll = new() { Name = "btnGetAll", Text = "Refresh", TabIndex = 5 };
    private readonly Button btnUpdate = new() { Name = "btnUpdate", Text = "Update selected", TabIndex = 6 };
    private readonly Button btnDelete = new() { Name = "btnDelete", Text = "Delete selected", TabIndex = 7 };

    public PetForm(PetRepository repository)
    {
        _repository = repository;
        Text = "VetCare Pet Records";
        Name = "PetForm";
        ClientSize = new Size(650, 460);
        MinimumSize = new Size(650, 400);
        StartPosition = FormStartPosition.CenterScreen;

        AddLabel("Pet name", 20, 25);
        AddLabel("Owner name", 20, 65);
        AddLabel("Species", 20, 105);
        Place(txtPetName, 170, 21, 455, 25, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
        Place(txtOwnerName, 170, 61, 455, 25, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
        Place(txtSpecies, 170, 101, 455, 25, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
        Place(lstPets, 20, 145, 605, 225,
            AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
        lstPets.DisplayMember = nameof(Pet.DisplayName);
        lstPets.SelectedIndexChanged += (_, _) => ShowSelection();

        Place(btnAdd, 20, 383, 95, 30, AnchorStyles.Bottom | AnchorStyles.Left);
        Place(btnGetAll, 125, 383, 95, 30, AnchorStyles.Bottom | AnchorStyles.Left);
        Place(btnUpdate, 230, 383, 120, 30, AnchorStyles.Bottom | AnchorStyles.Left);
        Place(btnDelete, 360, 383, 120, 30, AnchorStyles.Bottom | AnchorStyles.Left);
        var btnAppointments = new Button { Name = "btnAppointments", Text = "Appointments", TabIndex = 8 };
        Place(btnAppointments, 490, 383, 135, 30, AnchorStyles.Bottom | AnchorStyles.Right);
        Place(lblStatus, 20, 427, 605, 22,
            AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
        lblStatus.AutoEllipsis = true;

        btnAdd.Click += (_, _) => AddPet();
        btnGetAll.Click += (_, _) => LoadPets();
        btnUpdate.Click += (_, _) => UpdatePet();
        btnDelete.Click += (_, _) => DeletePet();
        btnAppointments.Click += (_, _) => new Form1().Show(this);
        AcceptButton = btnAdd;

        try
        {
            _repository.Initialize();
            LoadPets();
        }
        catch (Exception ex) when (IsDatabaseFailure(ex))
        {
            ShowDatabaseFailure(ex);
        }
    }

    private void AddLabel(string text, int x, int y) => Controls.Add(new Label
    {
        AutoSize = true, Text = text, Location = new Point(x, y), TabStop = false
    });

    private void Place(Control control, int x, int y, int width, int height, AnchorStyles anchor)
    {
        control.Location = new Point(x, y);
        control.Size = new Size(width, height);
        control.Anchor = anchor;
        Controls.Add(control);
    }

    private PetInput? ReadInput()
    {
        if (PetInput.TryCreate(txtPetName.Text, txtOwnerName.Text, txtSpecies.Text,
                out PetInput? input, out string error)) return input;
        MessageBox.Show(this, error, "Check pet details", MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        lblStatus.Text = error;
        return null;
    }

    private Pet? SelectedPet()
    {
        if (lstPets.SelectedItem is Pet pet) return pet;
        MessageBox.Show(this, "Select a pet first.", "No selection", MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        return null;
    }

    private void AddPet()
    {
        PetInput? input = ReadInput();
        if (input is null) return;
        try
        {
            long id = _repository.Add(input);
            LoadPets(id);
            lblStatus.Text = $"Added pet ID {id}.";
        }
        catch (Exception ex) when (IsDatabaseFailure(ex)) { ShowDatabaseFailure(ex); }
    }

    private void LoadPets(long? selectId = null)
    {
        try
        {
            long? id = selectId ?? (lstPets.SelectedItem as Pet)?.PetId;
            var pets = _repository.GetAll();
            lstPets.BeginUpdate();
            try
            {
                lstPets.Items.Clear();
                foreach (Pet pet in pets) lstPets.Items.Add(pet);
                if (id is not null)
                    foreach (Pet pet in lstPets.Items)
                        if (pet.PetId == id) { lstPets.SelectedItem = pet; break; }
            }
            finally { lstPets.EndUpdate(); }
            lblStatus.Text = $"Loaded {pets.Count} pet(s).";
        }
        catch (Exception ex) when (IsDatabaseFailure(ex)) { ShowDatabaseFailure(ex); }
    }

    private void UpdatePet()
    {
        Pet? selected = SelectedPet();
        if (selected is null) return;
        PetInput? input = ReadInput();
        if (input is null) return;
        try
        {
            bool updated = _repository.Update(selected.PetId, input);
            LoadPets(selected.PetId);
            lblStatus.Text = updated ? $"Updated pet ID {selected.PetId}." : "Pet no longer exists.";
        }
        catch (Exception ex) when (IsDatabaseFailure(ex)) { ShowDatabaseFailure(ex); }
    }

    private void DeletePet()
    {
        Pet? selected = SelectedPet();
        if (selected is null) return;
        if (MessageBox.Show(this, $"Delete pet ID {selected.PetId}?",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            lblStatus.Text = "Deletion canceled; pet kept.";
            return;
        }
        try
        {
            bool deleted = _repository.Delete(selected.PetId);
            LoadPets();
            lblStatus.Text = deleted ? $"Deleted pet ID {selected.PetId}." : "Pet no longer exists.";
        }
        catch (Exception ex) when (IsDatabaseFailure(ex)) { ShowDatabaseFailure(ex); }
    }

    private void ShowSelection()
    {
        if (lstPets.SelectedItem is not Pet pet) return;
        txtPetName.Text = pet.PetName;
        txtOwnerName.Text = pet.OwnerName;
        txtSpecies.Text = pet.Species;
        lblStatus.Text = $"Selected pet ID {pet.PetId}.";
    }

    private static bool IsDatabaseFailure(Exception ex) =>
        ex is PetDatabaseException or IOException or UnauthorizedAccessException or DllNotFoundException;

    private void ShowDatabaseFailure(Exception error)
    {
        // Keep filesystem paths and native SQLite details out of the user-facing screen.
        lblStatus.Text = "Database unavailable. Check the local data folder and try again.";
        MessageBox.Show(this, lblStatus.Text, "Database error", MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
