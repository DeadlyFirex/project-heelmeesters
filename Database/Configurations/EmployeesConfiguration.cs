using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Configurations;

public class EmployeesConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        // Relationships
        // Employee -> User
        builder
            .HasOne(p => p.User)
            .WithOne(e => e.Employee)
            .HasForeignKey<Employee>(pe => pe.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // Employee <-> EmployeeSpecialism
        builder
            .HasMany(e => e.Specializations)
            .WithMany(es => es.Employees)
            // Join table name
            .UsingEntity(j => j.ToTable("EmployeeEmployeeSpecialism"));

        // Employee <-> Treatment
        builder
            .HasMany(e => e.Treatments)
            .WithMany(t => t.Employees)
            .UsingEntity(j => j.ToTable("EmployeeTreatment"));
    }
}