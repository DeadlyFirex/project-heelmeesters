using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Configurations;

public class UsersConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // User <-> UserRole
        builder
            .HasMany(u => u.Roles)
            .WithMany(e => e.Users)
            // Join table name
            .UsingEntity(j => j.ToTable("UserUserRole"));
    }
}