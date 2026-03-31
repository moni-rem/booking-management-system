using System.Data.SqlClient;

namespace bookManagementSystem.config
{
    public static class db
    {
        public static string ConnectionString =>
            Environment.GetEnvironmentVariable("BOOKMS_CONNECTION_STRING")
            ?? @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=bookManagementSystem;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}



