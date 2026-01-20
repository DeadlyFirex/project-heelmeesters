using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class SchemaDbContext : DbContext
{
    public SchemaDbContext(DbContextOptions<SchemaDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Insurer> Insurer { get; set; }
    public DbSet<Audit> Audit { get; set; }
    
    public DbSet<UserRole> UserRole { get; set; }
    public DbSet<User> User { get; set; }
    public DbSet<EmployeeSpecialism> EmployeeSpecialism { get; set; }
    public DbSet<Employee> Employee { get; set; }
    public DbSet<Patient> Patient { get; set; }
    
    public DbSet<MedicalRecord> MedicalRecord { get; set; }
    public DbSet<Treatment> Treatment { get; set; }
    public DbSet<Referral> Referral { get; set; }
    public DbSet<Appointment> Appointment { get; set; }
    public DbSet<Declaration> Declaration { get; set; }
    public DbSet<DeclarationLine> DeclarationLine { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>()
        .Property(e => e.Active)
        .HasDefaultValue(true)
        .IsRequired();

        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchemaDbContext).Assembly);
    }
}