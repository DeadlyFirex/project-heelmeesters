using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;

namespace project_heelmeesters.Server.Utilities;

public static class DatabaseUtilities
{

    public enum DatabaseProvider
    {
        SQLite,
        SQLServer
    }

    public static bool TestDatabaseConnection(string connectionString)
    {
        try
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            return true;
        }
        catch (SqlException ex)
        {
            return ex.Message.Contains("Cannot open database");
        }
        catch
        {
            return false;
        }
    }

    public static void RegisterDbContext<TContext>(
        WebApplicationBuilder builder,
        DatabaseProvider provider,
        string? connectionString
    ) where TContext : DbContext
    {
        builder.Services.AddDbContext<TContext>(options =>
        {
            options.ConfigureWarnings(w =>
                w.Ignore(RelationalEventId.PendingModelChangesWarning))
                .EnableSensitiveDataLogging();

            if (provider == DatabaseProvider.SQLite)
            {
                options.UseSqlite(
                    "Data Source=Output/project_heelmeesters.db",
                    sql => sql.MigrationsAssembly("project_heelmeesters.Server")
                );
            }
            else
            {
                options.UseSqlServer(
                    connectionString!,
                    sql => sql.MigrationsAssembly("project_heelmeesters.Server")
                );
            }
        });
    }
}

