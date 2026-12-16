using ResponsiJunproApp.Models;
using ResponsiJunproApp.Repositories;

namespace ResponsiJunproApp
{
    public partial class Form1 : Form
    {
        private readonly DeveloperRepository _repo;
        private string? _selectedDevId;

        public Form1()
        {
            InitializeComponent();
            _repo = new DeveloperRepository();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!_repo.TestConnection(out string err))
            {
                MessageBox.Show("Gagal koneksi ke PostgreSQL: " + err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            try
            {
                cbProyek.DisplayMember = "nama_proyek";
                cbProyek.ValueMember = "id_proyek";
                cbProyek.DataSource = _repo.GetProyekList();

                cbStatus.DisplayMember = "nama_status";
                cbStatus.ValueMember = "id_status";
                cbStatus.DataSource = _repo.GetStatusList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error load combo box: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                dgvKinerja.DataSource = _repo.GetAllDevelopers();
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error load data: " + ex.Message);
            }
        }

        private void FormatGridColumns()
        {
            if (dgvKinerja.Columns.Count == 0) return;

            if (dgvKinerja.Columns.Contains("_id_proyek")) dgvKinerja.Columns["_id_proyek"]!.Visible = false;
            if (dgvKinerja.Columns.Contains("_id_status")) dgvKinerja.Columns["_id_status"]!.Visible = false;

            if (dgvKinerja.Columns.Contains("_id_dev")) dgvKinerja.Columns["_id_dev"]!.HeaderText = "ID";
            if (dgvKinerja.Columns.Contains("_nama")) dgvKinerja.Columns["_nama"]!.HeaderText = "Nama Developer";
            if (dgvKinerja.Columns.Contains("_proyek")) dgvKinerja.Columns["_proyek"]!.HeaderText = "Proyek";
            if (dgvKinerja.Columns.Contains("_status")) dgvKinerja.Columns["_status"]!.HeaderText = "Status";
            if (dgvKinerja.Columns.Contains("_fitur_selesai")) dgvKinerja.Columns["_fitur_selesai"]!.HeaderText = "Fitur";
            if (dgvKinerja.Columns.Contains("_jumlah_bug")) dgvKinerja.Columns["_jumlah_bug"]!.HeaderText = "Bug";
            if (dgvKinerja.Columns.Contains("_skor"))
            {
                dgvKinerja.Columns["_skor"]!.HeaderText = "Skor";
                dgvKinerja.Columns["_skor"]!.DefaultCellStyle.Format = "N2";
            }
            if (dgvKinerja.Columns.Contains("_gaji"))
            {
                dgvKinerja.Columns["_gaji"]!.HeaderText = "Gaji (Rp)";
                dgvKinerja.Columns["_gaji"]!.DefaultCellStyle.Format = "N0";
            }
        }

        private DeveloperPayroll CreatePayroll(string statusText, int fitur, int bug)
        {
            if (statusText.Trim().Equals("Freelance", StringComparison.OrdinalIgnoreCase) ||
                statusText.Trim().Equals("Freelancer", StringComparison.OrdinalIgnoreCase))
            {
                return new FreelancerPayroll(fitur, bug);
            }

            return new FulltimePayroll(fitur, bug);
        }

        private bool TryBuildDeveloperFromForm(out Developer? dev)
        {
            dev = null;

            if (cbProyek.SelectedValue == null || cbStatus.SelectedValue == null)
            {
                MessageBox.Show("Pilih proyek dan status kontrak dulu.");
                return false;
            }

            if (!int.TryParse(tbFitur.Text.Trim(), out int fitur))
            {
                MessageBox.Show("Fitur selesai harus berupa angka.");
                tbFitur.Focus();
                return false;
            }

            if (!int.TryParse(tbBug.Text.Trim(), out int bug))
            {
                MessageBox.Show("Jumlah bug harus berupa angka.");
                tbBug.Focus();
                return false;
            }

            try
            {
                string idProyek = cbProyek.SelectedValue.ToString()!;
                string idStatus = cbStatus.SelectedValue.ToString()!;

                DeveloperPayroll payroll = CreatePayroll(cbStatus.Text, fitur, bug);

                dev = new Developer(tbNama.Text, idProyek, idStatus, fitur, bug)
                {
                    Skor = payroll.HitungSkor(),
                    Gaji = payroll.HitungGaji()
                };

                return true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void ResetForm()
        {
            _selectedDevId = null;
            tbNama.Clear();
            tbFitur.Clear();
            tbBug.Clear();
            if (cbProyek.Items.Count > 0) cbProyek.SelectedIndex = 0;
            if (cbStatus.Items.Count > 0) cbStatus.SelectedIndex = 0;
            lblSelectedInfo.Text = "Terpilih: -";
            dgvKinerja.ClearSelection();
        }

        private void btnInsert_Click(object? sender, EventArgs e)
        {
            if (!TryBuildDeveloperFromForm(out Developer? dev) || dev == null)
                return;

            try
            {
                if (!_repo.CheckBudget(dev.IdProyek, dev.Gaji, out decimal sisaBudget))
                {
                    MessageBox.Show($"Gaji Rp {dev.Gaji:N0} melebihi sisa budget (Rp {sisaBudget:N0}).");
                    return;
                }

                if (_repo.Insert(dev))
                {
                    MessageBox.Show("Data berhasil ditambahkan.");
                    LoadData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Gagal menambahkan data.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Insert: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedDevId))
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu.");
                return;
            }

            if (!TryBuildDeveloperFromForm(out Developer? dev) || dev == null)
                return;

            dev.IdDev = _selectedDevId;

            try
            {
                if (!_repo.CheckBudget(dev.IdProyek, dev.Gaji, out decimal sisaBudget, dev.IdDev))
                {
                    MessageBox.Show($"Gaji baru Rp {dev.Gaji:N0} melebihi sisa budget (Rp {sisaBudget:N0}).");
                    return;
                }

                if (_repo.Update(dev))
                {
                    MessageBox.Show("Data berhasil diperbarui.");
                    LoadData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Gagal memperbarui data.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update: " + ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedDevId))
            {
                MessageBox.Show("Pilih data di tabel yang ingin dihapus.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Hapus data '{tbNama.Text}'?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                if (_repo.Delete(_selectedDevId))
                {
                    MessageBox.Show("Data berhasil dihapus.");
                    LoadData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Gagal menghapus data.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete: " + ex.Message);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ResetForm();
        }

        private void dgvKinerja_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvKinerja.Rows[e.RowIndex];
            _selectedDevId = row.Cells["_id_dev"].Value?.ToString();
            tbNama.Text = row.Cells["_nama"].Value?.ToString() ?? "";

            if (row.Cells["_id_proyek"].Value != null)
                cbProyek.SelectedValue = row.Cells["_id_proyek"].Value.ToString();

            if (row.Cells["_id_status"].Value != null)
                cbStatus.SelectedValue = row.Cells["_id_status"].Value.ToString();

            tbFitur.Text = row.Cells["_fitur_selesai"].Value?.ToString() ?? "0";
            tbBug.Text = row.Cells["_jumlah_bug"].Value?.ToString() ?? "0";

            lblSelectedInfo.Text = $"Terpilih: {_selectedDevId} - {tbNama.Text}";
        }
    }
}
