using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class DeclarationsDbContext : DbContext
{
    public DeclarationsDbContext(DbContextOptions<DeclarationsDbContext> options)
        : base(options)
    {
    }
 
    public DbSet<Declaration> Declaration { get; set; } = null!;
    public DbSet<DeclarationLine> DeclarationLine { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relationships
        // Declarations -> Patients
        modelBuilder.Entity<Declaration>()
            .HasOne(d => d.Patient)
            .WithMany(u => u.Declarations)
            .HasForeignKey(du => du.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Declarations -> Employees
        modelBuilder.Entity<Declaration>()
            .HasOne(d => d.Specialist)
            .WithMany(u => u.Declarations)
            .HasForeignKey(du => du.SpecialistId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Declaration -> Insurer
        modelBuilder.Entity<Declaration>()
            .HasOne(d => d.Insurer)
            .WithMany(u => u.Declarations)
            .HasForeignKey(du => du.InsurerId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Declaration -> Appointment
        modelBuilder.Entity<Declaration>()
            .HasOne(d => d.Appointment)
            .WithMany(a => a.Declarations)
            .HasForeignKey(da => da.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // DeclarationLine -> Treatment
        modelBuilder.Entity<DeclarationLine>()
            .HasOne(d => d.Treatment)
            .WithMany(t => t.Lines)
            .HasForeignKey(dt => dt.TreatmentId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // DeclarationLine -> Declaration
        modelBuilder.Entity<DeclarationLine>()
            .HasOne(d => d.Declaration)
            .WithMany(l => l.Lines)
            .HasForeignKey(dl => dl.DeclarationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}