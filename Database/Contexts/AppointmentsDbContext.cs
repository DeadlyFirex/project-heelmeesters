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
        // Relation: Patient to Appointments
        modelBuilder.Entity<Appointments>()
            .HasOne(a => a.Patient)
            .WithMany() 
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict); 

        // Relation: Doctor to Appointments
        modelBuilder.Entity<Appointments>()
            .HasOne(a => a.Doctor)
            .WithMany()
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}

