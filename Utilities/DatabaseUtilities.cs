using Microsoft.Data.SqlClient;

namespace project_heelmeesters.Server.Utilities;

public static class DatabaseUtilities
{
    public static bool TestDatabaseConnection(string connectionString)
    {
        try
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }
}

