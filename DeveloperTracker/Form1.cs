namespace DeveloperTracker;

public partial class Form1 : Form
{
    private int selectedId = -1;
    private bool refreshing;
    public Form1() => InitializeComponent();

    private void Form1_Load(object? sender, EventArgs e)
    {
        try
        {
            cmbStatusKontrak.Items.AddRange(new object[] { "Freelance", "Fulltime" });
            cmbStatusKontrak.SelectedIndex = 0;
            cmbProyek.DisplayMember = "nama_proyek";
            cmbProyek.ValueMember = "id_proyek";
            cmbProyek.DataSource = Database.LoadProyek();
            RefreshData();
        }
        catch (Exception ex) { TampilError(ex); }
    }

    private void RefreshData()
    {
        refreshing = true;
        try
        {
            dgvDeveloper.DataSource = Database.LoadDeveloper();
            dgvDeveloper.Columns["id_proyek"]!.Visible = false;
            string[] keys = { "id_developer", "nama_dev", "nama_proyek", "status_kontrak", "fitur_selesai", "jumlah_bug", "skor", "total_gaji" };
            string[] judul = { "ID", "Nama Developer", "Proyek", "Kontrak", "Fitur", "Bug", "Skor", "Total Gaji (Rp)" };
            for (int i = 0; i < keys.Length; i++) dgvDeveloper.Columns[keys[i]]!.HeaderText = judul[i];
            dgvDeveloper.Columns["skor"]!.DefaultCellStyle.Format = "N2";
            dgvDeveloper.Columns["total_gaji"]!.DefaultCellStyle.Format = "N2";
            ClearForm();
        }
        finally { refreshing = false; }
    }

    private Developer AmbilInput()
    {
        if (string.IsNullOrWhiteSpace(txtNamaDeveloper.Text)) throw new ArgumentException("Isi nama developer.");
        if (cmbProyek.SelectedValue is not string idProyek) throw new ArgumentException("Pilih proyek.");
        Developer d = cmbStatusKontrak.Text switch
        {
            "Freelance" => new FreelanceDeveloper(),
            "Fulltime" => new FulltimeDeveloper(),
            _ => throw new ArgumentException("Pilih status kontrak.")
        };
        d.Id = selectedId;
        d.Nama = txtNamaDeveloper.Text;
        d.IdProyek = idProyek;
        d.Fitur = (int)numFitur.Value;
        d.Bug = (int)numBug.Value;
        return d;
    }

    private void btnInsert_Click(object? sender, EventArgs e) => Simpan(false);
    private void btnUpdate_Click(object? sender, EventArgs e) => Simpan(true);

    private void Simpan(bool update)
    {
        try
        {
            if (update && selectedId < 0) throw new ArgumentException("Pilih baris data terlebih dahulu.");
            Database.Simpan(AmbilInput(), update);
            RefreshData();
            MessageBox.Show(update ? "Data berhasil diubah." : "Data berhasil ditambahkan.");
        }
        catch (Exception ex) { TampilError(ex); }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (selectedId < 0) { MessageBox.Show("Pilih baris data terlebih dahulu."); return; }
        if (MessageBox.Show("Hapus developer terpilih?", "Konfirmasi", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { Database.Delete(selectedId); RefreshData(); MessageBox.Show("Data berhasil dihapus."); }
        catch (Exception ex) { TampilError(ex); }
    }

    private void dgvDeveloper_SelectionChanged(object? sender, EventArgs e)
    {
        if (refreshing) return;
        if (dgvDeveloper.SelectedRows.Count == 0) { selectedId = -1; return; }
        var r = dgvDeveloper.SelectedRows[0];
        if (r.DataBoundItem == null) return;
        selectedId = Convert.ToInt32(r.Cells["id_developer"].Value);
        txtNamaDeveloper.Text = Convert.ToString(r.Cells["nama_dev"].Value);
        cmbProyek.SelectedValue = r.Cells["id_proyek"].Value;
        cmbStatusKontrak.SelectedItem = r.Cells["status_kontrak"].Value;
        numFitur.Value = Convert.ToDecimal(r.Cells["fitur_selesai"].Value);
        numBug.Value = Convert.ToDecimal(r.Cells["jumlah_bug"].Value);
    }

    private void btnClear_Click(object? sender, EventArgs e) => ClearForm();

    private void ClearForm()
    {
        selectedId = -1;
        txtNamaDeveloper.Clear();
        if (cmbProyek.Items.Count > 0) cmbProyek.SelectedIndex = 0;
        if (cmbStatusKontrak.Items.Count > 0) cmbStatusKontrak.SelectedIndex = 0;
        numFitur.Value = numBug.Value = 0;
        dgvDeveloper.ClearSelection();
        txtNamaDeveloper.Focus();
    }

    private static void TampilError(Exception ex) => MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
