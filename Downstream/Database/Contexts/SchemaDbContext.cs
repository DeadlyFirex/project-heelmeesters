using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Downstream.Database.Models;

namespace project_heelmeesters.Downstream.Database.Contexts;

public class SchemaDbContext : DbContext
{
    public SchemaDbContext(DbContextOptions<SchemaDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Declaration> Declaration { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchemaDbContext).Assembly);
    }
}