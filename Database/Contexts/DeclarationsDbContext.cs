using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class DeclarationsDbContext : DbContext
{

    // TODO: Add appointment to declaration
    public DeclarationsDbContext(DbContextOptions<DeclarationsDbContext> options)
        : base(options)
    {
    }
 
    public DbSet<Declaration> Declaration { get; set; } = null!;
    public DbSet<DeclarationLine> DeclarationLine { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Declaration <-> declarationline -- one to many
        modelBuilder.Entity<Declaration>()
            .HasMany(d => d.Lines)
            .WithOne(l => l.Declaration)
            .HasForeignKey(l => l.DeclarationId)
            .OnDelete(DeleteBehavior.Restrict);
         
    }
}