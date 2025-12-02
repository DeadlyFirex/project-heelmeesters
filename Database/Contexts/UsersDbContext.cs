using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Database.Models.Join;

namespace project_heelmeesters.Server.Database.Contexts
{
    public class UsersDbContext : DbContext
    {
        public UsersDbContext(DbContextOptions<UsersDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users { get; set; } = null!;
        public DbSet<UserRoles> UserRoles { get; set; } = null!;
        public DbSet<UsersSpecialisms> UsersSpecialisms { get; set; } = null!;
        public DbSet<UserUserRole> UserUserRoles { get; set; } = null!;
        public DbSet<UserUserSpecialism> UserUserSpecialisms { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Users
            modelBuilder.Entity<Users>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
                entity.Property(u => u.BirthDate).IsRequired();
                entity.Property(u => u.Gender).HasMaxLength(50);
                entity.Property(u => u.Role).HasMaxLength(50);
                entity.Property(u => u.BigNumber).HasMaxLength(50);
                entity.Property(u => u.Specialisme).HasMaxLength(100);
            });

            // UserRoles lookup
            modelBuilder.Entity<UserRoles>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name).IsRequired().HasMaxLength(100);
                entity.Property(r => r.Employee).IsRequired();
            });

            // UsersSpecialisms lookup
            modelBuilder.Entity<UsersSpecialisms>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Code).IsRequired().HasMaxLength(100);
            });

            // Join: Users <-> UserRoles
            modelBuilder.Entity<UserUserRole>(entity =>
            {
                entity.HasKey(ur => new { ur.UserId, ur.RoleId });

                entity.HasOne(ur => ur.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserUsers)
                    .HasForeignKey(ur => ur.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.ToTable("UserUserRoles");
            });

            // Join: Users <-> UsersSpecialisms
            modelBuilder.Entity<UserUserSpecialism>(entity =>
            {
                entity.HasKey(us => new { us.UserId, us.SpecialismId });

                entity.HasOne(us => us.User)
                    .WithMany(u => u.UserSpecialisms)
                    .HasForeignKey(us => us.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(us => us.Specialism)
                    .WithMany(s => s.UserUsers)
                    .HasForeignKey(us => us.SpecialismId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.ToTable("UserUserSpecialisms");
            });

            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            /*
             *             // Seeders
               // Roles
               modelBuilder.Entity<UserRoles>().HasData(
                   new UserRoles { Id = 1, Name = "patient",  Employee = false },
                   new UserRoles { Id = 2, Name = "doctor",   Employee = true  },
                   new UserRoles { Id = 3, Name = "nurse",    Employee = true  },
                   new UserRoles { Id = 4, Name = "admin",    Employee = true  }
               );

               // Specialisms
               modelBuilder.Entity<UsersSpecialisms>().HasData(
                   new UsersSpecialisms { Id = 1, Name = "Cardiology",   Code = "CARD" },
                   new UsersSpecialisms { Id = 2, Name = "Dermatology",  Code = "DERM" },
                   new UsersSpecialisms { Id = 3, Name = "General",      Code = "GEN"  }
               );

               // Users (example hashes, replace with real ones)
               modelBuilder.Entity<Users>().HasData(
                   new Users
                   {
                       Id = 1,
                       Name = "Alice Patient",
                       Email = "alice@example.com",
                       PasswordHash = "HASHED_PASSWORD_1",
                       BirthDate = new DateTime(1990, 1, 1),
                       Gender = "F",
                       Role = "patient",
                       BigNumber = null,
                       Specialisme = null
                   },
                   new Users
                   {
                       Id = 2,
                       Name = "Bob Doctor",
                       Email = "bob@example.com",
                       PasswordHash = "HASHED_PASSWORD_2",
                       BirthDate = new DateTime(1980, 5, 10),
                       Gender = "M",
                       Role = "doctor",
                       BigNumber = "BIG123",
                       Specialisme = "Cardiology"
                   },
                   new Users
                   {
                       Id = 3,
                       Name = "Carol Admin",
                       Email = "carol@example.com",
                       PasswordHash = "HASHED_PASSWORD_3",
                       BirthDate = new DateTime(1985, 3, 20),
                       Gender = "F",
                       Role = "admin",
                       BigNumber = null,
                       Specialisme = null
                   }
               );

               // User <-> Role links
               modelBuilder.Entity<UserUserRole>().HasData(
                   // Alice: patient
                   new UserUserRole { UserId = 1, RoleId = 1 },

                   // Bob: doctor + employee (doctor role)
                   new UserUserRole { UserId = 2, RoleId = 2 },

                   // Carol: admin + employee (admin role)
                   new UserUserRole { UserId = 3, RoleId = 4 }
               );

               // User <-> Specialism links
               modelBuilder.Entity<UserUserSpecialism>().HasData(
                   // Bob: Cardiology + General
                   new UserUserSpecialism { UserId = 2, SpecialismId = 1 },
                   new UserUserSpecialism { UserId = 2, SpecialismId = 3 }
               );

               // SQLite specific column types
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

                   modelBuilder.Entity<UserRoles>(entity =>
                   {
                       entity.Property(e => e.Name).HasColumnType("TEXT");
                   });

                   modelBuilder.Entity<UsersSpecialisms>(entity =>
                   {
                       entity.Property(e => e.Name).HasColumnType("TEXT");
                       entity.Property(e => e.Code).HasColumnType("TEXT");
                   });
               }
             
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EFDataSeeding;Trusted_Connection=True;ConnectRetryCount=0")
                .UseSeeding((context, _) =>
                {
                    var testBlog = context.Set<Blog>().FirstOrDefault(b => b.Url == "http://test.com");
                    if (testBlog == null)
                    {
                        context.Set<Blog>().Add(new Blog { Url = "http://test.com" });
                        context.SaveChanges();
                    }
                })
                .UseAsyncSeeding(async (context, _, cancellationToken) =>
                {
                    var testBlog = await context.Set<Blog>().FirstOrDefaultAsync(b => b.Url == "http://test.com", cancellationToken);
                    if (testBlog == null)
                    {
                        context.Set<Blog>().Add(new Blog { Url = "http://test.com" });
                        await context.SaveChangesAsync(cancellationToken);
                    }
                });
            */
        }
    }
}
