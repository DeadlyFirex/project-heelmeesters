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

            modelBuilder.Ignore<User>(); // Ignore User entity in this contex to avoid migration conflicts (creating Users table again)
            modelBuilder.Ignore<UserRole>(); // Ignore UserRole entity in this contex to avoid migration conflicts (creating UserRoles table again)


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
