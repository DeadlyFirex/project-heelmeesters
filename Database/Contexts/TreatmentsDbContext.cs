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

            modelBuilder.Entity<User>().Ignore(u => u.PatientReferrals);
            modelBuilder.Entity<User>().Ignore(u => u.GpReferrals);

            // Relationships
            // Treatments <-> Specialisms
            modelBuilder.Entity<Treatment>()
                .HasOne(s => s.Specialism)
                .WithMany(t => t.Treatments)
                .HasForeignKey(st => st.SpecialismId);
        }
    }
}