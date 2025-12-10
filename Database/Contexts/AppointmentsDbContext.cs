using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class AppointmentsDbContext : DbContext
{
    public AppointmentsDbContext(DbContextOptions<AppointmentsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Appointment> Appointment { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Relationships
        // Appointments -> Patient
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(ap => ap.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment -> Employee
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Specialist)
            .WithMany(e => e.Appointments)
            .HasForeignKey(ae => ae.SpecialistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

