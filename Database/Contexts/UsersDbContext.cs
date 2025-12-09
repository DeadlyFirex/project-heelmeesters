using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts

{
    public class UsersDbContext : DbContext
    {
        public UsersDbContext(DbContextOptions<UsersDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> User { get; set; } = null!;
        public DbSet<UserRole> UserRole { get; set; } = null!;
        public DbSet<UserSpecialism> UserSpecialism { get; set; } = null!;
        public DbSet<AuditTrail> AuditTrails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Relationships
            // Users <-> UserRole
            modelBuilder.Entity<User>()
                .HasMany(u => u.Roles)
                .WithMany(r => r.Users)
                // Join table name
                .UsingEntity(j => j.ToTable("UserUserRole"));

            // Users <-> UserSpecialism
            modelBuilder.Entity<User>()
                .HasMany(u => u.Specializations)
                .WithMany(s => s.Users)
                // Join table name
                .UsingEntity(j => j.ToTable("UserUserSpecialism"));

            // --- One-to-Many: User -> AuditTrail ---
            modelBuilder.Entity<AuditTrail>()
                .HasOne(a => a.User)
                .WithMany(u => u.AuditTrails)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);

                // Self-referencing relationship: User -> GeneralPracticer (huisarts)
            modelBuilder.Entity<User>()
                .HasOne(u => u.GeneralPracticer)
                .WithMany(gp => gp.Patients)
                .HasForeignKey(u => u.GeneralPracticerId)
                .OnDelete(DeleteBehavior.Restrict); // voorkomt cascade delete
        }
    }
}
