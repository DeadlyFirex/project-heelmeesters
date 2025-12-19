using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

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
        catch (SqlException ex)
        {
            return ex.Message.Contains("Cannot open database");
        }
        catch
        {
            return false;
        }
    }
    
    public static void RegisterDbContext<TContext>(WebApplicationBuilder builder, string? connectionString) where TContext : DbContext
    {
        if (connectionString == null)
        {
            builder.Services.AddDbContext<TContext>(options =>
                options.ConfigureWarnings(w =>
                        w.Ignore(RelationalEventId.PendingModelChangesWarning))
                    .UseSqlite($"Data Source=Output/project_heelmeesters.db", 
                        sql => sql.MigrationsAssembly("project_heelmeesters.Server")
                        ).EnableSensitiveDataLogging()
                );
            return;
        }
        builder.Services.AddDbContext<TContext>(options =>
            options.ConfigureWarnings(w =>
                    w.Ignore(RelationalEventId.PendingModelChangesWarning))
                .UseSqlServer(connectionString, 
                    sql => sql.MigrationsAssembly("project_heelmeesters.Server")
                    )
            );
    }
}

