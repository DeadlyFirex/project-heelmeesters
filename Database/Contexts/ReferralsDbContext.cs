using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts
{
    public class ReferralsDbContext : DbContext
    {
        public ReferralsDbContext(DbContextOptions<ReferralsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Referral> Referral { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationships
            // Referrals <-> Users
            modelBuilder.Entity<Referral>()
                .HasOne(u => u.Patient)
                .WithMany(r => r.PatientReferrals)
                .HasForeignKey(ur => ur.PatientId);

            // Referrals <-> Users
            modelBuilder.Entity<Referral>()
                .HasOne(u => u.GeneralPractitioner)
                .WithMany(r => r.GpReferrals)
                .HasForeignKey(ur => ur.GeneralPractitionerId);


            // Referrals <-> Treatments
            modelBuilder.Entity<Referral>()
                .HasOne(t => t.Treatment)
                .WithMany()
                .HasForeignKey(tr => tr.TreatmentId);
        }
    }
}
