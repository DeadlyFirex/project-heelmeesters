using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class AppointmentsDbContext : DbContext
{
    public AppointmentsDbContext(DbContextOptions<AppointmentsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Appointments> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {     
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
}

