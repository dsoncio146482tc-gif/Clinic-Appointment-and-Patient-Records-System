
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace ClinicSystem.UI.Data
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString;

        public static SqlConnection GetConnection()
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "The ClinicDB connection string is missing from App.config.");
            }

            return new SqlConnection(connectionString);
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    message = "Successfully connected to ClinicDB!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Database connection failed: " + ex.Message;
                return false;
            }
        }
    }
}