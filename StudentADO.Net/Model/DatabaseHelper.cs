using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace StudentADO.Net.Model
{
    public static class DatabaseHelper
    {
        private static string? _connectionString;

        public static void Init(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("DefaultConnection not found in configuration.");
        }

        public static SqlConnection GetConnection()
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("DatabaseHelper not initialized.");

            return new SqlConnection(_connectionString);
        }
    }
}
