using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts
{
    public class DeclarationsDbContext : DbContext
    {
        public DeclarationsDbContext(DbContextOptions<DeclarationsDbContext> options)
            : base(options)
        {
        }

        // Keep naming consistent with UsersDbContext (singular DbSet property names)
        public DbSet<Declaration> Declaration { get; set; } = null!;
        public DbSet<DeclarationLine> DeclarationLine { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --------------------------
            // Declaration
            // --------------------------
            modelBuilder.Entity<Declaration>(entity =>
            {
                entity.ToTable("Declarations");

                entity.HasKey(d => d.Id);

                entity.HasIndex(d => d.DeclarationNumber)
                      .IsUnique();

                entity.Property(d => d.DeclarationNumber)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(d => d.InsurancePolicyNumber)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(d => d.Status)
                      .HasConversion<int>();

                entity.Property(d => d.InsurerResponseCode)
                      .HasMaxLength(50);

                entity.Property(d => d.InsurerResponseDescription)
                      .HasMaxLength(500);

                // Declaration (1) -> (many) DeclarationLine
                entity.HasMany(d => d.Lines)
                      .WithOne(l => l.Declaration)
                      .HasForeignKey(l => l.DeclarationId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // --------------------------
            // DeclarationLine
            // --------------------------
            modelBuilder.Entity<DeclarationLine>(entity =>
            {
                entity.ToTable("DeclarationLines");

                entity.HasKey(l => l.Id);

                entity.Property(l => l.TreatmentCode)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(l => l.Description)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(l => l.Amount)
                      .HasColumnType("decimal(18,2)");
            });
        }
    }
}