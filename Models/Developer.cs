namespace ResponsiJunproApp.Models
{
    public class Developer
    {
        private string _idDev = "";
        private string _nama = "";
        private string _idProyek = "";
        private string _idStatus = "";
        private int _fiturSelesai;
        private int _jumlahBug;
        private decimal _skor;
        private decimal _gaji;

        public string IdDev
        {
            get { return _idDev; }
            set { _idDev = value?.Trim() ?? ""; }
        }

        public string Nama
        {
            get { return _nama; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama developer harus diisi.");
                _nama = value.Trim();
            }
        }

        public string IdProyek
        {
            get { return _idProyek; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Proyek harus dipilih.");
                _idProyek = value.Trim();
            }
        }

        public string IdStatus
        {
            get { return _idStatus; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Status kontrak harus dipilih.");
                _idStatus = value.Trim();
            }
        }

        public int FiturSelesai
        {
            get { return _fiturSelesai; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Fitur selesai tidak boleh negatif.");
                _fiturSelesai = value;
            }
        }

        public int JumlahBug
        {
            get { return _jumlahBug; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Jumlah bug tidak boleh negatif.");
                _jumlahBug = value;
            }
        }

        public decimal Skor
        {
            get { return _skor; }
            set { _skor = value; }
        }

        public decimal Gaji
        {
            get { return _gaji; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Gaji tidak boleh negatif.");
                _gaji = value;
            }
        }

        public Developer() { }

        public Developer(string nama, string idProyek, string idStatus, int fiturSelesai, int jumlahBug)
        {
            Nama = nama;
            IdProyek = idProyek;
            IdStatus = idStatus;
            FiturSelesai = fiturSelesai;
            JumlahBug = jumlahBug;
        }
    }
}
