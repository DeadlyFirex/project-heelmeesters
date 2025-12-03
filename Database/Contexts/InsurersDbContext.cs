using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts
{
    public class InsurersDbContext : DbContext
    {
        public InsurersDbContext(DbContextOptions<InsurersDbContext> options)
            : base(options)
        {
        }

        public DbSet<Insurer> Insurer { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationships
            // Insurer <-> User
            modelBuilder.Entity<Insurer>()
                .HasMany(i => i.Users)
                .WithOne(u => u.Insurer)
                .HasForeignKey(u => u.InsurerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
