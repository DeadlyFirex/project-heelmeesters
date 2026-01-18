using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class MedicalRecordsContext : DbContext
{
    public MedicalRecordsContext(DbContextOptions<MedicalRecordsContext> options)
        : base(options)
    {
    }

    public DbSet<MedicalRecord> MedicalRecord { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MedicalRecordsContext).Assembly);
    }
}
