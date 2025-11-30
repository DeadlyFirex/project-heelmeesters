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

        public DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(u => u.PasswordHash)
                      .IsRequired();

                entity.Property(u => u.BirthDate)
                      .IsRequired();

                entity.Property(u => u.Gender)
                      .HasMaxLength(50);

                entity.Property(u => u.Role)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(u => u.BigNumber)
                      .HasMaxLength(50);

                entity.Property(u => u.Specialisme)
                      .HasMaxLength(100);

                entity.Property(u => u.EmailVerified)
                      .IsRequired();
            });
            if (Database.ProviderName == "Microsoft.EntityFrameworkCore.Sqlite")
            {
                modelBuilder.Entity<Users>(entity =>
                {
                    entity.Property(e => e.Email).HasColumnType("TEXT");
                    entity.Property(e => e.PasswordHash).HasColumnType("TEXT");
                    entity.Property(e => e.Role).HasColumnType("TEXT");
                    entity.Property(e => e.Gender).HasColumnType("TEXT");
                    entity.Property(e => e.BigNumber).HasColumnType("TEXT");
                    entity.Property(e => e.Specialisme).HasColumnType("TEXT");
                });
            }
            base.OnModelCreating(modelBuilder);
        }
    }
}