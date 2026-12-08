using System.Drawing;
using System.Windows.Forms;

namespace Week5_Activity.Students;

public sealed class StudentForm : Form
{
    private readonly StudentRepository _repository;
    private readonly TextBox txtFullName = new() { Name = "txtFullName", TabIndex = 0, MaxLength = 100 };
    private readonly TextBox txtCourse = new() { Name = "txtCourse", TabIndex = 1, MaxLength = 20 };
    private readonly TextBox txtYearLevel = new() { Name = "txtYearLevel", TabIndex = 2, MaxLength = 4 };
    private readonly ListBox lstStudents = new() { Name = "lstStudents", TabIndex = 3 };
    private readonly Label lblStatus = new() { Name = "lblStatus", Text = "Ready." };
    private readonly Button btnAdd = new() { Name = "btnAdd", Text = "Add", TabIndex = 4 };
    private readonly Button btnGetAll = new() { Name = "btnGetAll", Text = "Refresh", TabIndex = 5 };
    private readonly Button btnUpdate = new() { Name = "btnUpdate", Text = "Update selected", TabIndex = 6 };
    private readonly Button btnDelete = new() { Name = "btnDelete", Text = "Delete selected", TabIndex = 7 };

    public StudentForm(StudentRepository repository)
    {
        _repository = repository;
        Text = "Student records (fictional data only)";
        Name = "StudentForm";
        ClientSize = new Size(650, 460);
        MinimumSize = new Size(650, 400);
        StartPosition = FormStartPosition.CenterScreen;

        AddLabel("Full name", 20, 25);
        AddLabel("Course", 20, 65);
        AddLabel("Year level (1–4)", 20, 105);
        Place(txtFullName, 170, 21, 455, 25, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
        Place(txtCourse, 170, 61, 455, 25, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
        Place(txtYearLevel, 170, 101, 100, 25, AnchorStyles.Top | AnchorStyles.Left);
        Place(lstStudents, 20, 145, 605, 225,
            AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
        lstStudents.DisplayMember = nameof(Student.FullName);
        lstStudents.SelectedIndexChanged += (_, _) => ShowSelection();

        Place(btnAdd, 20, 383, 95, 30, AnchorStyles.Bottom | AnchorStyles.Left);
        Place(btnGetAll, 125, 383, 95, 30, AnchorStyles.Bottom | AnchorStyles.Left);
        Place(btnUpdate, 230, 383, 120, 30, AnchorStyles.Bottom | AnchorStyles.Left);
        Place(btnDelete, 360, 383, 120, 30, AnchorStyles.Bottom | AnchorStyles.Left);
        var btnAppointments = new Button { Name = "btnAppointments", Text = "Appointments", TabIndex = 8 };
        Place(btnAppointments, 490, 383, 135, 30, AnchorStyles.Bottom | AnchorStyles.Right);
        Place(lblStatus, 20, 427, 605, 22,
            AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
        lblStatus.AutoEllipsis = true;

        btnAdd.Click += (_, _) => AddStudent();
        btnGetAll.Click += (_, _) => LoadStudents();
        btnUpdate.Click += (_, _) => UpdateStudent();
        btnDelete.Click += (_, _) => DeleteStudent();
        btnAppointments.Click += (_, _) => new Form1().Show(this);
        AcceptButton = btnAdd;

        try
        {
            _repository.Initialize();
            LoadStudents();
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

    private StudentInput? ReadInput()
    {
        if (StudentInput.TryCreate(txtFullName.Text, txtCourse.Text, txtYearLevel.Text,
                out StudentInput? input, out string error)) return input;
        MessageBox.Show(this, error, "Check student details", MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        lblStatus.Text = error;
        return null;
    }

    private Student? SelectedStudent()
    {
        if (lstStudents.SelectedItem is Student student) return student;
        MessageBox.Show(this, "Select a student first.", "No selection", MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        return null;
    }

    private void AddStudent()
    {
        StudentInput? input = ReadInput();
        if (input is null) return;
        try
        {
            long id = _repository.Add(input);
            LoadStudents(id);
            lblStatus.Text = $"Added student ID {id}.";
        }
        catch (Exception ex) when (IsDatabaseFailure(ex)) { ShowDatabaseFailure(ex); }
    }

    private void LoadStudents(long? selectId = null)
    {
        try
        {
            long? id = selectId ?? (lstStudents.SelectedItem as Student)?.StudentId;
            var students = _repository.GetAll();
            lstStudents.BeginUpdate();
            try
            {
                lstStudents.Items.Clear();
                foreach (Student student in students) lstStudents.Items.Add(student);
                if (id is not null)
                    foreach (Student student in lstStudents.Items)
                        if (student.StudentId == id) { lstStudents.SelectedItem = student; break; }
            }
            finally { lstStudents.EndUpdate(); }
            lblStatus.Text = $"Loaded {students.Count} student(s).";
        }
        catch (Exception ex) when (IsDatabaseFailure(ex)) { ShowDatabaseFailure(ex); }
    }

    private void UpdateStudent()
    {
        Student? selected = SelectedStudent();
        if (selected is null) return;
        StudentInput? input = ReadInput();
        if (input is null) return;
        try
        {
            bool updated = _repository.Update(selected.StudentId, input);
            LoadStudents(selected.StudentId);
            lblStatus.Text = updated ? $"Updated student ID {selected.StudentId}." : "Student no longer exists.";
        }
        catch (Exception ex) when (IsDatabaseFailure(ex)) { ShowDatabaseFailure(ex); }
    }

    private void DeleteStudent()
    {
        Student? selected = SelectedStudent();
        if (selected is null) return;
        if (MessageBox.Show(this, $"Delete student ID {selected.StudentId}?",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            lblStatus.Text = "Deletion canceled; student kept.";
            return;
        }
        try
        {
            bool deleted = _repository.Delete(selected.StudentId);
            LoadStudents();
            lblStatus.Text = deleted ? $"Deleted student ID {selected.StudentId}." : "Student no longer exists.";
        }
        catch (Exception ex) when (IsDatabaseFailure(ex)) { ShowDatabaseFailure(ex); }
    }

    private void ShowSelection()
    {
        if (lstStudents.SelectedItem is not Student student) return;
        txtFullName.Text = student.FullName;
        txtCourse.Text = student.Course;
        txtYearLevel.Text = student.YearLevel.ToString();
        lblStatus.Text = $"Selected student ID {student.StudentId}.";
    }

    private static bool IsDatabaseFailure(Exception ex) =>
        ex is StudentDatabaseException or IOException or UnauthorizedAccessException or DllNotFoundException;

    private void ShowDatabaseFailure(Exception error)
    {
        // Keep filesystem paths and native SQLite details out of the user-facing screen.
        lblStatus.Text = "Database unavailable. Check the local data folder and try again.";
        MessageBox.Show(this, lblStatus.Text, "Database error", MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
