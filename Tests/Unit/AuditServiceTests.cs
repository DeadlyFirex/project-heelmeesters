using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Services;
using Xunit;


namespace project_heelmeesters.Tests.Services
{
    public class AuditServiceTests
    {
        private UsersDbContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<UsersDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new UsersDbContext(options);
        }

        [Fact]
        public async Task LogAsync_ShouldAddEntryForValidInput()
        {
            using var context = GetInMemoryContext();
            var auditService = new AuditService(context);

            await auditService.LogAsync(42, "Login_Success", "User", "user@example.com", "User logged in");

            var entry = await context.AuditTrails.FirstOrDefaultAsync();
            Assert.NotNull(entry);
            Assert.Equal(42, entry.UserId);
            Assert.Equal("Login_Success", entry.ActionType);
            Assert.Equal("User", entry.EntityName);
            Assert.Equal("user@example.com", entry.EntityId);
            Assert.Equal("User logged in", entry.Notes);
            Assert.True(entry.Timestamp <= DateTime.UtcNow);
        }

        [Fact]
        public async Task LogAsync_ShouldSerializeOldAndNewValues()
        {
            using var context = GetInMemoryContext();
            var auditService = new AuditService(context);

            var oldValues = new { Name = "Old" };
            var newValues = new { Name = "New" };

            await auditService.LogAsync(1, "Update", "Entity", "id123", "Updated entity", oldValues, newValues);

            var entry = await context.AuditTrails.FirstOrDefaultAsync();
            Assert.NotNull(entry);
            Assert.Contains("\"Name\":\"Old\"", entry.OldValues!);
            Assert.Contains("\"Name\":\"New\"", entry.NewValues!);
        }
    }
}
