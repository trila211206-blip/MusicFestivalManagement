
using System;
using Microsoft.Data.SqlClient;

namespace MusicFestivalManagement.Data.Database
{
    // Creates connections to the SQL Server database.
    public static class DatabaseConnection
    {
        public static SqlConnection CreateConnection()
        {
            // Read the database password from Windows.
            string? password = Environment.GetEnvironmentVariable(
                "MUSIC_FESTIVAL_DB_PASSWORD");

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Database password is not configured.");
            }

            // Configure the SQL Server connection.
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = "localhost,1433",
                InitialCatalog = "MusicFestivalDB",
                UserID = "sa",
                Password = password,
                TrustServerCertificate = true,
                ConnectTimeout = 10
            };

            builder["Encrypt"] = "True";

            // Return a new connection.
            return new SqlConnection(builder.ConnectionString);
        }
    }
}
