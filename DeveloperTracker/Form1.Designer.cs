namespace DeveloperTracker;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblTitle = null!;
    private Label lblNama = null!;
    private Label lblProyek = null!;
    private Label lblStatus = null!;
    private Label lblFitur = null!;
    private Label lblBug = null!;

    private GroupBox grpDeveloper = null!;
    private GroupBox grpKinerja = null!;
    private GroupBox grpDaftar = null!;

    private TextBox txtNamaDeveloper = null!;

    private ComboBox cmbProyek = null!;
    private ComboBox cmbStatusKontrak = null!;

    private NumericUpDown numFitur = null!;
    private NumericUpDown numBug = null!;

    private Button btnInsert = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnClear = null!;

    private DataGridView dgvDeveloper = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblNama = new Label();
        lblProyek = new Label();
        lblStatus = new Label();
        lblFitur = new Label();
        lblBug = new Label();

        grpDeveloper = new GroupBox();
        grpKinerja = new GroupBox();
        grpDaftar = new GroupBox();

        txtNamaDeveloper = new TextBox();

        cmbProyek = new ComboBox();
        cmbStatusKontrak = new ComboBox();

        numFitur = new NumericUpDown();
        numBug = new NumericUpDown();

        btnInsert = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();

        dgvDeveloper = new DataGridView();

        grpDeveloper.SuspendLayout();
        grpKinerja.SuspendLayout();
        grpDaftar.SuspendLayout();

        ((System.ComponentModel.ISupportInitialize)numFitur).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBug).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvDeveloper).BeginInit();

        SuspendLayout();

        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Developer Team Performance Tracker";
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(25, 48, 74);
        lblTitle.Location = new Point(24, 18);
        lblTitle.Size = new Size(850, 40);

        grpDeveloper.Name = "grpDeveloper";
        grpDeveloper.Text = "DATA DEVELOPER";
        grpDeveloper.Location = new Point(24, 75);
        grpDeveloper.Size = new Size(478, 160);

        lblNama.Text = "Nama Developer";
        lblNama.Location = new Point(14, 30);
        lblNama.Size = new Size(142, 25);

        lblProyek.Text = "Pilih Proyek";
        lblProyek.Location = new Point(14, 70);
        lblProyek.Size = new Size(142, 25);

        lblStatus.Text = "Status Kontrak";
        lblStatus.Location = new Point(14, 110);
        lblStatus.Size = new Size(142, 25);

        txtNamaDeveloper.Name = "txtNamaDeveloper";
        txtNamaDeveloper.Location = new Point(163, 27);
        txtNamaDeveloper.Size = new Size(295, 27);
        txtNamaDeveloper.MaxLength = 100;

        cmbProyek.Name = "cmbProyek";
        cmbProyek.Location = new Point(163, 67);
        cmbProyek.Size = new Size(295, 28);
        cmbProyek.DropDownStyle = ComboBoxStyle.DropDownList;

        cmbStatusKontrak.Name = "cmbStatusKontrak";
        cmbStatusKontrak.Location = new Point(163, 107);
        cmbStatusKontrak.Size = new Size(295, 28);
        cmbStatusKontrak.DropDownStyle = ComboBoxStyle.DropDownList;

        grpDeveloper.Controls.AddRange(new Control[]
        {
            lblNama,
            lblProyek,
            lblStatus,
            txtNamaDeveloper,
            cmbProyek,
            cmbStatusKontrak
        });

        grpKinerja.Name = "grpKinerja";
        grpKinerja.Text = "DATA KINERJA";
        grpKinerja.Location = new Point(518, 75);
        grpKinerja.Size = new Size(374, 160);

        lblFitur.Text = "Fitur Selesai";
        lblFitur.Location = new Point(18, 38);
        lblFitur.Size = new Size(142, 25);

        lblBug.Text = "Jumlah Bug";
        lblBug.Location = new Point(18, 88);
        lblBug.Size = new Size(142, 25);

        numFitur.Name = "numFitur";
        numFitur.Location = new Point(170, 35);
        numFitur.Size = new Size(178, 27);
        numFitur.Maximum = 100000;

        numBug.Name = "numBug";
        numBug.Location = new Point(170, 85);
        numBug.Size = new Size(178, 27);
        numBug.Maximum = 100000;

        grpKinerja.Controls.AddRange(new Control[]
        {
            lblFitur,
            lblBug,
            numFitur,
            numBug
        });

        btnInsert.Name = "btnInsert";
        btnInsert.Text = "INSERT";
        btnInsert.Location = new Point(24, 248);
        btnInsert.Size = new Size(150, 38);
        btnInsert.Click += btnInsert_Click;

        btnUpdate.Name = "btnUpdate";
        btnUpdate.Text = "UPDATE";
        btnUpdate.Location = new Point(186, 248);
        btnUpdate.Size = new Size(150, 38);
        btnUpdate.Click += btnUpdate_Click;

        btnDelete.Name = "btnDelete";
        btnDelete.Text = "DELETE";
        btnDelete.Location = new Point(348, 248);
        btnDelete.Size = new Size(150, 38);
        btnDelete.Click += btnDelete_Click;

        btnClear.Name = "btnClear";
        btnClear.Text = "CLEAR";
        btnClear.Location = new Point(510, 248);
        btnClear.Size = new Size(150, 38);
        btnClear.Click += btnClear_Click;

        grpDaftar.Name = "grpDaftar";
        grpDaftar.Text = "DAFTAR PERFORMA TIM";
        grpDaftar.Location = new Point(24, 301);
        grpDaftar.Size = new Size(868, 325);

        grpDaftar.Anchor = AnchorStyles.Top |
                          AnchorStyles.Bottom |
                          AnchorStyles.Left |
                          AnchorStyles.Right;

        dgvDeveloper.Name = "dgvDeveloper";
        dgvDeveloper.Location = new Point(12, 28);
        dgvDeveloper.Size = new Size(844, 284);

        dgvDeveloper.Anchor = AnchorStyles.Top |
                             AnchorStyles.Bottom |
                             AnchorStyles.Left |
                             AnchorStyles.Right;

        dgvDeveloper.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        dgvDeveloper.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        dgvDeveloper.ReadOnly = true;
        dgvDeveloper.MultiSelect = false;
        dgvDeveloper.AllowUserToAddRows = false;
        dgvDeveloper.AllowUserToDeleteRows = false;
        dgvDeveloper.RowHeadersVisible = false;
        dgvDeveloper.BackgroundColor = Color.White;

        dgvDeveloper.SelectionChanged +=
            dgvDeveloper_SelectionChanged;

        grpDaftar.Controls.Add(dgvDeveloper);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;

        ClientSize = new Size(916, 650);
        MinimumSize = new Size(932, 690);
        BackColor = Color.FromArgb(246, 248, 251);

        Controls.AddRange(new Control[]
        {
            lblTitle,
            grpDeveloper,
            grpKinerja,
            btnInsert,
            btnUpdate,
            btnDelete,
            btnClear,
            grpDaftar
        });

        Name = "Form1";
        Text = "Developer Tracker";
        StartPosition = FormStartPosition.CenterScreen;

        Load += Form1_Load;

        grpDeveloper.ResumeLayout(false);
        grpDeveloper.PerformLayout();

        grpKinerja.ResumeLayout(false);
        grpDaftar.ResumeLayout(false);

        ((System.ComponentModel.ISupportInitialize)numFitur).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBug).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvDeveloper).EndInit();

        ResumeLayout(false);
    }
}