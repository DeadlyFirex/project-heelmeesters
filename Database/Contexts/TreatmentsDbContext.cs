using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts
{
    public class TreatmentsDbContext : DbContext
    {
        public TreatmentsDbContext(DbContextOptions<TreatmentsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Treatment> Treatment { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Ignore<UserSpecialism>(); // Ignore User entity in this contex to avoid migration conflicts (creating UserSpecialisms table again)

            // Relationships
            // Treatments <-> Specialisms
            modelBuilder.Entity<Treatment>()
                .HasOne(s => s.Specialism)
                .WithMany(t => t.Treatments)
                .HasForeignKey(st => st.SpecialismId);
        }
    }
}