using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace project_heelmeesters.Server.Database.Contexts
{
    public class MyCarsDbContext : DbContext
    {
        public MyCarsDbContext(DbContextOptions<MyCarsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Owner> Owners { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Owner>(eb =>
            {
                eb.HasKey(o => o.Id);
                eb.Property(o => o.Name).IsRequired().HasMaxLength(200);
                eb.Property(o => o.Email).HasMaxLength(200);
            });

            modelBuilder.Entity<Car>(cb =>
            {
                cb.HasKey(c => c.Id);
                cb.Property(c => c.Make).IsRequired().HasMaxLength(100);
                cb.Property(c => c.Model).IsRequired().HasMaxLength(100);
                cb.Property(c => c.Year).IsRequired();
                cb.HasOne(c => c.Owner)
                  .WithMany(o => o.Cars)
                  .HasForeignKey(c => c.OwnerId)
                  .OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }

    public class Owner
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Email { get; set; }

        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }

    public class Car
    {
        public int Id { get; set; }

        [Required]
        public string Make { get; set; }

        [Required]
        public string Model { get; set; }

        public int Year { get; set; }

        public int OwnerId { get; set; }
        public Owner Owner { get; set; }
    }
}
