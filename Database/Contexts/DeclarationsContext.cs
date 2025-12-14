using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class DeclarationsContext : DbContext
{
    public DeclarationsContext(DbContextOptions<DeclarationsContext> options)
        : base(options)
    {
    }
 
    public DbSet<Declaration> Declaration { get; set; } = null!;
    public DbSet<DeclarationLine> DeclarationLine { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchemaDbContext).Assembly);
    }
}