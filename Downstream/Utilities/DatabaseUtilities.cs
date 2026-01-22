using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using project_heelmeesters.Downstream.Models.Enums;

namespace project_heelmeesters.Downstream.Utilities;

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
        SQLTypeEnum sqlType,
        string? connectionString
    ) where TContext : DbContext
    {
        builder.Services.AddDbContext<TContext>(options =>
        {
            options.ConfigureWarnings(w =>
                w.Ignore(RelationalEventId.PendingModelChangesWarning))
                .EnableSensitiveDataLogging();

            if (sqlType == SQLTypeEnum.SQLite)
            {
                options.UseSqlite(
                    "Data Source=Output/project_heelmeesters.db",
                    sql => sql.MigrationsAssembly("project_heelmeesters.Downstream")
                );
            }
            else
            {
                options.UseSqlServer(
                    connectionString!,
                    sql => sql.MigrationsAssembly("project_heelmeesters.Downstream")
                );
            }
        });
    }
}

