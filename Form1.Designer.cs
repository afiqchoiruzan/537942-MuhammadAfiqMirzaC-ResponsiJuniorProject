namespace ResponsiJunproApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;

        private GroupBox gbDataDeveloper = null!;
        private Label lblNama = null!;
        private TextBox tbNama = null!;
        private Label lblProyek = null!;
        private ComboBox cbProyek = null!;
        private Label lblStatus = null!;
        private ComboBox cbStatus = null!;

        private GroupBox gbDataKinerja = null!;
        private Label lblFitur = null!;
        private TextBox tbFitur = null!;
        private Label lblBug = null!;
        private TextBox tbBug = null!;

        private Label lblSelectedInfo = null!;
        private Button btnInsert = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        private GroupBox gbTabel = null!;
        private DataGridView dgvKinerja = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();

            gbDataDeveloper = new GroupBox();
            lblNama = new Label();
            tbNama = new TextBox();
            lblProyek = new Label();
            cbProyek = new ComboBox();
            lblStatus = new Label();
            cbStatus = new ComboBox();

            gbDataKinerja = new GroupBox();
            lblFitur = new Label();
            tbFitur = new TextBox();
            lblBug = new Label();
            tbBug = new TextBox();

            lblSelectedInfo = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            gbTabel = new GroupBox();
            dgvKinerja = new DataGridView();

            pnlHeader.SuspendLayout();
            gbDataDeveloper.SuspendLayout();
            gbDataKinerja.SuspendLayout();
            gbTabel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKinerja).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = Color.FromArgb(24, 58, 102);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1020, 72);
            pnlHeader.TabIndex = 0;

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "DEVTRACKER";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.LightSteelBlue;
            lblSubtitle.Location = new Point(22, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Developer Team Performance Tracker";

            gbDataDeveloper.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbDataDeveloper.Location = new Point(20, 88);
            gbDataDeveloper.Name = "gbDataDeveloper";
            gbDataDeveloper.Size = new Size(340, 200);
            gbDataDeveloper.TabIndex = 1;
            gbDataDeveloper.TabStop = false;
            gbDataDeveloper.Text = "DATA DEVELOPER";
            gbDataDeveloper.Controls.Add(lblNama);
            gbDataDeveloper.Controls.Add(tbNama);
            gbDataDeveloper.Controls.Add(lblProyek);
            gbDataDeveloper.Controls.Add(cbProyek);
            gbDataDeveloper.Controls.Add(lblStatus);
            gbDataDeveloper.Controls.Add(cbStatus);

            lblNama.AutoSize = true;
            lblNama.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblNama.Location = new Point(16, 28);
            lblNama.Name = "lblNama";
            lblNama.Text = "Nama Developer";

            tbNama.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            tbNama.Location = new Point(16, 48);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(305, 25);
            tbNama.TabIndex = 0;

            lblProyek.AutoSize = true;
            lblProyek.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblProyek.Location = new Point(16, 82);
            lblProyek.Name = "lblProyek";
            lblProyek.Text = "Pilih Proyek";

            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProyek.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(16, 102);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(305, 24);
            cbProyek.TabIndex = 1;

            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblStatus.Location = new Point(16, 136);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Status Kontrak";

            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(16, 156);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(305, 24);
            cbStatus.TabIndex = 2;

            gbDataKinerja.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbDataKinerja.Location = new Point(20, 300);
            gbDataKinerja.Name = "gbDataKinerja";
            gbDataKinerja.Size = new Size(340, 150);
            gbDataKinerja.TabIndex = 2;
            gbDataKinerja.TabStop = false;
            gbDataKinerja.Text = "DATA KINERJA";
            gbDataKinerja.Controls.Add(lblFitur);
            gbDataKinerja.Controls.Add(tbFitur);
            gbDataKinerja.Controls.Add(lblBug);
            gbDataKinerja.Controls.Add(tbBug);

            lblFitur.AutoSize = true;
            lblFitur.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblFitur.Location = new Point(16, 28);
            lblFitur.Name = "lblFitur";
            lblFitur.Text = "Fitur Selesai (Jumlah fitur yang dikerjakan)";

            tbFitur.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            tbFitur.Location = new Point(16, 48);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(305, 25);
            tbFitur.TabIndex = 0;

            lblBug.AutoSize = true;
            lblBug.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblBug.Location = new Point(16, 84);
            lblBug.Name = "lblBug";
            lblBug.Text = "Jumlah Bug (Jumlah bug yang ditemukan)";

            tbBug.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            tbBug.Location = new Point(16, 104);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(305, 25);
            tbBug.TabIndex = 1;

            lblSelectedInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblSelectedInfo.ForeColor = Color.DimGray;
            lblSelectedInfo.Location = new Point(20, 460);
            lblSelectedInfo.Name = "lblSelectedInfo";
            lblSelectedInfo.Size = new Size(340, 44);
            lblSelectedInfo.Text = "Terpilih: -";

            btnInsert.BackColor = Color.FromArgb(22, 163, 74);
            btnInsert.FlatStyle = FlatStyle.Flat;
            btnInsert.FlatAppearance.BorderSize = 0;
            btnInsert.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnInsert.ForeColor = Color.White;
            btnInsert.Location = new Point(20, 514);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(164, 38);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;

            btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(196, 514);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(164, 38);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(20, 562);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(164, 38);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            btnClear.BackColor = Color.FromArgb(100, 116, 139);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(196, 562);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(164, 38);
            btnClear.TabIndex = 6;
            btnClear.Text = "RESET";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;

            gbTabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbTabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbTabel.Location = new Point(380, 88);
            gbTabel.Name = "gbTabel";
            gbTabel.Size = new Size(620, 512);
            gbTabel.TabIndex = 7;
            gbTabel.TabStop = false;
            gbTabel.Text = "DAFTAR PERFORMA TIM";
            gbTabel.Controls.Add(dgvKinerja);

            dgvKinerja.AllowUserToAddRows = false;
            dgvKinerja.AllowUserToDeleteRows = false;
            dgvKinerja.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKinerja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKinerja.BackgroundColor = Color.White;
            dgvKinerja.BorderStyle = BorderStyle.FixedSingle;
            dgvKinerja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKinerja.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvKinerja.Location = new Point(12, 26);
            dgvKinerja.MultiSelect = false;
            dgvKinerja.Name = "dgvKinerja";
            dgvKinerja.ReadOnly = true;
            dgvKinerja.RowHeadersVisible = false;
            dgvKinerja.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKinerja.Size = new Size(596, 472);
            dgvKinerja.TabIndex = 0;
            dgvKinerja.CellClick += dgvKinerja_CellClick;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1020, 620);
            Controls.Add(gbTabel);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(lblSelectedInfo);
            Controls.Add(gbDataKinerja);
            Controls.Add(gbDataDeveloper);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(920, 620);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DevTracker - Developer Team Performance Tracker";
            Load += Form1_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            gbDataDeveloper.ResumeLayout(false);
            gbDataDeveloper.PerformLayout();
            gbDataKinerja.ResumeLayout(false);
            gbDataKinerja.PerformLayout();
            gbTabel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKinerja).EndInit();
            ResumeLayout(false);
        }
    }
}
