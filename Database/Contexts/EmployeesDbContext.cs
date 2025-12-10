using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class EmployeesDbContext : DbContext
{
    public EmployeesDbContext(DbContextOptions<EmployeesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employee { get; set; } = null!;
    public DbSet<EmployeeRole> EmployeeRole { get; set; } = null!;
    public DbSet<EmployeeSpecialism> EmployeeSpecialism { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Relationships
        // Patient -> User
        modelBuilder.Entity<Employee>()
            .HasOne(p => p.User)
            .WithOne(e => e.Employee)
            .HasForeignKey<Employee>(pe => pe.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Employee <-> EmployeeRole
        modelBuilder.Entity<Employee>()
            .HasMany(e => e.Roles)
            .WithMany(er => er.Employees)
            // Join table name
            .UsingEntity(j => j.ToTable("EmployeeEmployeeRole"));

        // Employee <-> EmployeeSpecialism
        modelBuilder.Entity<Employee>()
            .HasMany(e => e.Specializations)
            .WithMany(es => es.Employees)
            // Join table name
            .UsingEntity(j => j.ToTable("EmployeeEmployeeSpecialism"));
    }
}
