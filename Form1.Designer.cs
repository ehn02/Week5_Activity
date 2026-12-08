#nullable enable
namespace Week5_Activity;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblPetName = null!;
    private Label lblOwnerName = null!;
    private Label lblAppointment = null!;
    private TextBox txtPetName = null!;
    private TextBox txtOwnerName = null!;
    private DateTimePicker dtpAppointment = null!;
    private CheckBox chkFollowUp = null!;
    private Button btnAdd = null!;
    private ListBox lstAppointments = null!;
    private Button btnReschedule = null!;
    private Button btnCancel = null!;
    private Button btnRemove = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblPetName = new Label();
        lblOwnerName = new Label();
        lblAppointment = new Label();
        txtPetName = new TextBox();
        txtOwnerName = new TextBox();
        dtpAppointment = new DateTimePicker();
        chkFollowUp = new CheckBox();
        btnAdd = new Button();
        lstAppointments = new ListBox();
        btnReschedule = new Button();
        btnCancel = new Button();
        btnRemove = new Button();
        lblStatus = new Label();
        SuspendLayout();

        lblPetName.AutoSize = true;
        lblPetName.Location = new Point(24, 26);
        lblPetName.Name = "lblPetName";
        lblPetName.Text = "Pet name";
        lblOwnerName.AutoSize = true;
        lblOwnerName.Location = new Point(24, 66);
        lblOwnerName.Name = "lblOwnerName";
        lblOwnerName.Text = "Owner name";
        lblAppointment.AutoSize = true;
        lblAppointment.Location = new Point(24, 106);
        lblAppointment.Name = "lblAppointment";
        lblAppointment.Text = "Date and time";

        txtPetName.Location = new Point(145, 22);
        txtPetName.Name = "txtPetName";
        txtPetName.Size = new Size(330, 23);
        txtPetName.TabIndex = 0;
        txtPetName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtOwnerName.Location = new Point(145, 62);
        txtOwnerName.Name = "txtOwnerName";
        txtOwnerName.Size = new Size(330, 23);
        txtOwnerName.TabIndex = 1;
        txtOwnerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        dtpAppointment.CustomFormat = "MMM d, yyyy  h:mm tt";
        dtpAppointment.Format = DateTimePickerFormat.Custom;
        dtpAppointment.Location = new Point(145, 102);
        dtpAppointment.Name = "dtpAppointment";
        dtpAppointment.Size = new Size(330, 23);
        dtpAppointment.TabIndex = 2;
        dtpAppointment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        chkFollowUp.AutoSize = true;
        chkFollowUp.Location = new Point(145, 140);
        chkFollowUp.Name = "chkFollowUp";
        chkFollowUp.Text = "Follow-up appointment";
        chkFollowUp.TabIndex = 3;

        btnAdd.Location = new Point(145, 174);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(110, 30);
        btnAdd.Text = "Add";
        btnAdd.TabIndex = 4;
        btnAdd.Click += btnAdd_Click;

        lstAppointments.Location = new Point(24, 225);
        lstAppointments.Name = "lstAppointments";
        lstAppointments.Size = new Size(451, 164);
        lstAppointments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstAppointments.TabIndex = 5;
        lstAppointments.HorizontalScrollbar = true;

        btnReschedule.Location = new Point(24, 406);
        btnReschedule.Name = "btnReschedule";
        btnReschedule.Size = new Size(110, 30);
        btnReschedule.Text = "Reschedule";
        btnReschedule.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnReschedule.TabIndex = 6;
        btnReschedule.Click += btnReschedule_Click;
        btnCancel.Location = new Point(145, 406);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(110, 30);
        btnCancel.Text = "Cancel visit";
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCancel.TabIndex = 7;
        btnCancel.Click += btnCancel_Click;
        btnRemove.Location = new Point(266, 406);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(110, 30);
        btnRemove.Text = "Remove";
        btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRemove.TabIndex = 8;
        btnRemove.Click += btnRemove_Click;

        lblStatus.Location = new Point(24, 451);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(451, 23);
        lblStatus.Text = "Ready. Enter appointment details to begin.";
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoEllipsis = true;

        AcceptButton = btnAdd;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(500, 490);
        MinimumSize = new Size(500, 420);
        Controls.AddRange(new Control[] { lblPetName, lblOwnerName, lblAppointment, txtPetName,
            txtOwnerName, dtpAppointment, chkFollowUp, btnAdd, lstAppointments,
            btnReschedule, btnCancel, btnRemove, lblStatus });
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "VetCare Appointments";
        ResumeLayout(false);
        PerformLayout();
    }
}
