namespace ResponsiJunproApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader = null!;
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
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(224, 224, 224);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1020, 72);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 20F);
            lblSubtitle.ForeColor = Color.Black;
            lblSubtitle.Location = new Point(284, 19);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(453, 37);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "Developer Team Performance Tracker";
            // 
            // gbDataDeveloper
            // 
            gbDataDeveloper.Controls.Add(lblNama);
            gbDataDeveloper.Controls.Add(tbNama);
            gbDataDeveloper.Controls.Add(lblProyek);
            gbDataDeveloper.Controls.Add(cbProyek);
            gbDataDeveloper.Controls.Add(lblStatus);
            gbDataDeveloper.Controls.Add(cbStatus);
            gbDataDeveloper.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbDataDeveloper.Location = new Point(20, 88);
            gbDataDeveloper.Name = "gbDataDeveloper";
            gbDataDeveloper.Size = new Size(340, 200);
            gbDataDeveloper.TabIndex = 1;
            gbDataDeveloper.TabStop = false;
            gbDataDeveloper.Text = "DATA DEVELOPER";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Font = new Font("Segoe UI", 9F);
            lblNama.Location = new Point(16, 28);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(95, 15);
            lblNama.TabIndex = 0;
            lblNama.Text = "Nama Developer";
            // 
            // tbNama
            // 
            tbNama.Font = new Font("Segoe UI", 9.5F);
            tbNama.Location = new Point(16, 46);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(164, 24);
            tbNama.TabIndex = 0;
            // 
            // lblProyek
            // 
            lblProyek.AutoSize = true;
            lblProyek.Font = new Font("Segoe UI", 9F);
            lblProyek.Location = new Point(16, 82);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(69, 15);
            lblProyek.TabIndex = 1;
            lblProyek.Text = "Pilih Proyek";
            // 
            // cbProyek
            // 
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProyek.Font = new Font("Segoe UI", 9.5F);
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(16, 102);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(305, 25);
            cbProyek.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.Location = new Point(16, 136);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(83, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status Kontrak";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.Font = new Font("Segoe UI", 9.5F);
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(16, 156);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(305, 25);
            cbStatus.TabIndex = 2;
            // 
            // gbDataKinerja
            // 
            gbDataKinerja.Controls.Add(lblFitur);
            gbDataKinerja.Controls.Add(tbFitur);
            gbDataKinerja.Controls.Add(lblBug);
            gbDataKinerja.Controls.Add(tbBug);
            gbDataKinerja.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbDataKinerja.Location = new Point(20, 300);
            gbDataKinerja.Name = "gbDataKinerja";
            gbDataKinerja.Size = new Size(340, 150);
            gbDataKinerja.TabIndex = 2;
            gbDataKinerja.TabStop = false;
            gbDataKinerja.Text = "DATA KINERJA";
            // 
            // lblFitur
            // 
            lblFitur.AutoSize = true;
            lblFitur.Font = new Font("Segoe UI", 9F);
            lblFitur.Location = new Point(16, 28);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(229, 15);
            lblFitur.TabIndex = 0;
            lblFitur.Text = "Fitur Selesai (Jumlah fitur yang dikerjakan)";
            // 
            // tbFitur
            // 
            tbFitur.Font = new Font("Segoe UI", 9.5F);
            tbFitur.Location = new Point(16, 48);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(305, 24);
            tbFitur.TabIndex = 0;
            // 
            // lblBug
            // 
            lblBug.AutoSize = true;
            lblBug.Font = new Font("Segoe UI", 9F);
            lblBug.Location = new Point(16, 84);
            lblBug.Name = "lblBug";
            lblBug.Size = new Size(231, 15);
            lblBug.TabIndex = 1;
            lblBug.Text = "Jumlah Bug (Jumlah bug yang ditemukan)";
            // 
            // tbBug
            // 
            tbBug.Font = new Font("Segoe UI", 9.5F);
            tbBug.Location = new Point(16, 104);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(305, 24);
            tbBug.TabIndex = 1;
            // 
            // lblSelectedInfo
            // 
            lblSelectedInfo.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSelectedInfo.ForeColor = Color.DimGray;
            lblSelectedInfo.Location = new Point(20, 460);
            lblSelectedInfo.Name = "lblSelectedInfo";
            lblSelectedInfo.Size = new Size(340, 44);
            lblSelectedInfo.TabIndex = 8;
            lblSelectedInfo.Text = "Terpilih: -";
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.Gray;
            btnInsert.FlatAppearance.BorderSize = 0;
            btnInsert.FlatStyle = FlatStyle.Flat;
            btnInsert.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnInsert.ForeColor = Color.White;
            btnInsert.Location = new Point(20, 514);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(164, 38);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Gray;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(196, 514);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(164, 38);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Gray;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(20, 562);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(164, 38);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gray;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(196, 562);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(164, 38);
            btnClear.TabIndex = 6;
            btnClear.Text = "RESET";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // gbTabel
            // 
            gbTabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbTabel.Controls.Add(dgvKinerja);
            gbTabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbTabel.Location = new Point(380, 88);
            gbTabel.Name = "gbTabel";
            gbTabel.Size = new Size(620, 512);
            gbTabel.TabIndex = 7;
            gbTabel.TabStop = false;
            gbTabel.Text = "DAFTAR PERFORMA TIM";
            // 
            // dgvKinerja
            // 
            dgvKinerja.AllowUserToAddRows = false;
            dgvKinerja.AllowUserToDeleteRows = false;
            dgvKinerja.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKinerja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKinerja.BackgroundColor = Color.White;
            dgvKinerja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKinerja.Font = new Font("Segoe UI", 9F);
            dgvKinerja.Location = new Point(12, 26);
            dgvKinerja.MultiSelect = false;
            dgvKinerja.Name = "dgvKinerja";
            dgvKinerja.ReadOnly = true;
            dgvKinerja.RowHeadersVisible = false;
            dgvKinerja.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKinerja.Size = new Size(596, 472);
            dgvKinerja.TabIndex = 0;
            dgvKinerja.CellClick += dgvKinerja_CellClick;
            // 
            // Form1
            // 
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
