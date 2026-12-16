using System.Data;
using Npgsql;
using ResponsiJunproApp.Models;

namespace ResponsiJunproApp.Repositories
{
    public class DeveloperRepository : DatabaseConnection
    {
        public DeveloperRepository() : base() { }

        public DeveloperRepository(string connString) : base(connString) { }

        public DataTable GetProyekList()
        {
            var dt = new DataTable();
            using var conn = CreateConnection();
            conn.Open();

            string sql = "SELECT id_proyek, nama_proyek, budget FROM proyek ORDER BY id_proyek";
            using var da = new NpgsqlDataAdapter(sql, conn);
            da.Fill(dt);
            return dt;
        }

        public DataTable GetStatusList()
        {
            var dt = new DataTable();
            using var conn = CreateConnection();
            conn.Open();

            string sql = "SELECT id_status, nama_status FROM status ORDER BY id_status";
            using var da = new NpgsqlDataAdapter(sql, conn);
            da.Fill(dt);
            return dt;
        }

        public DataTable GetAllDevelopers()
        {
            var dt = new DataTable();
            using var conn = CreateConnection();
            conn.Open();

            string sql = "SELECT * FROM dev_select()";
            using var da = new NpgsqlDataAdapter(sql, conn);
            da.Fill(dt);
            return dt;
        }

        public bool CheckBudget(string idProyek, decimal gajiBaru, out decimal sisaBudget, string? idDevLama = null)
        {
            using var conn = CreateConnection();
            conn.Open();

            string sqlTotal = @"
                SELECT COALESCE(SUM(gaji), 0)
                FROM developer
                WHERE id_proyek = @id_proyek
                  AND (@id_dev IS NULL OR id_dev != @id_dev)";

            decimal totalExisting;
            using (var cmd = new NpgsqlCommand(sqlTotal, conn))
            {
                cmd.Parameters.AddWithValue("@id_proyek", idProyek);
                cmd.Parameters.AddWithValue("@id_dev", (object?)idDevLama ?? DBNull.Value);
                totalExisting = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            string sqlBudget = "SELECT budget FROM proyek WHERE id_proyek = @id_proyek";
            decimal budgetProyek;
            using (var cmd = new NpgsqlCommand(sqlBudget, conn))
            {
                cmd.Parameters.AddWithValue("@id_proyek", idProyek);
                budgetProyek = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            sisaBudget = budgetProyek - totalExisting;
            return (totalExisting + gajiBaru) <= budgetProyek;
        }

        public bool Insert(Developer dev)
        {
            using var conn = CreateConnection();
            conn.Open();

            string sql = "SELECT dev_insert(@nama, @id_proyek, @id_status, @fitur, @bug, @skor, @gaji)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nama", dev.Nama);
            cmd.Parameters.AddWithValue("@id_proyek", dev.IdProyek);
            cmd.Parameters.AddWithValue("@id_status", dev.IdStatus);
            cmd.Parameters.AddWithValue("@fitur", dev.FiturSelesai);
            cmd.Parameters.AddWithValue("@bug", dev.JumlahBug);
            cmd.Parameters.AddWithValue("@skor", dev.Skor);
            cmd.Parameters.AddWithValue("@gaji", dev.Gaji);

            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public bool Update(Developer dev)
        {
            using var conn = CreateConnection();
            conn.Open();

            string sql = "SELECT dev_update(@id_dev, @nama, @id_proyek, @id_status, @fitur, @bug, @skor, @gaji)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_dev", dev.IdDev);
            cmd.Parameters.AddWithValue("@nama", dev.Nama);
            cmd.Parameters.AddWithValue("@id_proyek", dev.IdProyek);
            cmd.Parameters.AddWithValue("@id_status", dev.IdStatus);
            cmd.Parameters.AddWithValue("@fitur", dev.FiturSelesai);
            cmd.Parameters.AddWithValue("@bug", dev.JumlahBug);
            cmd.Parameters.AddWithValue("@skor", dev.Skor);
            cmd.Parameters.AddWithValue("@gaji", dev.Gaji);

            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public bool Delete(string idDev)
        {
            using var conn = CreateConnection();
            conn.Open();

            string sql = "SELECT dev_delete(@id_dev)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_dev", idDev);

            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }
    }
}
