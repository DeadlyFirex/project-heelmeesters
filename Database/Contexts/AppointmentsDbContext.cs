using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts
{
    public class AppointmentsDbContext : DbContext
    {
        public AppointmentsDbContext(DbContextOptions<AppointmentsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Appointments> Appointments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Users
            modelBuilder.Entity<Users>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Id);
            });   
            
            // Appointments
            // patient
            modelBuilder.Entity<Appointments>()
                .HasOne(a => a.Patient)
                .WithMany() 
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict); 

            // doctor
            modelBuilder.Entity<Appointments>()
                .HasOne(a => a.Doctor)
                .WithMany()
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        { 
           
        }
    }
}
