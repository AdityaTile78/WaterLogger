using Microsoft.Data.SqlClient;
using WaterLogger.Models;

namespace WaterLogger.Data
{
    public class DbHelper
    {

        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<WaterLog> GetAllLogs()
        {
            var list = new List<WaterLog>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM WaterLogs ORDER BY Date DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new WaterLog
                        {
                            id = (int)reader["Id"],
                            date = (DateTime)reader["Date"],
                            GlassDrank = (int)reader["GlassDrank"]
                        });
                    }
                }
            }
            return list;
        }

        public void AddLog(WaterLog log)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "INSERT INTO WaterLogs (Date, GlassDrank) VALUES (@Date, @GlassDrank)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Date", log.date);
                    cmd.Parameters.AddWithValue("@GlassDrank", log.GlassDrank);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
