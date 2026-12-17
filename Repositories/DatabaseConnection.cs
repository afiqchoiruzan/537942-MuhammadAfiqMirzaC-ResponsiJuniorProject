using Npgsql;

namespace ResponsiJunproApp.Repositories
{
    public class DatabaseConnection
    {
        protected string ConnString { get; set; }

        public DatabaseConnection()
        {
            ConnString = "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=Responsi";
        }
        
        public DatabaseConnection(string customConnString)
        {
            ConnString = customConnString;
        }

        protected NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(ConnString);
        }

        public bool TestConnection(out string errorMessage)
        {
            return TestConnection(ConnString, out errorMessage);
        }

        public bool TestConnection(string connString, out string errorMessage)
        {
            try
            {
                using var conn = new NpgsqlConnection(connString);
                conn.Open();
                errorMessage = "";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
