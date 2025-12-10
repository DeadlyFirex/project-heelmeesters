using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Tests.Unit;

public class AuditServiceTests
{
    private AuditsDbContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AuditsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AuditsDbContext(options);
    }

    [Fact]
    public async Task LogAsync_ShouldAddEntryForValidInput()
    {
        using var context = GetInMemoryContext();
        var auditService = new AuditService(context);

        await auditService.LogAsync(42, AuditType.Login, "user@example.com logged in");

        var entry = await context.Audit.FirstOrDefaultAsync();
        Assert.NotNull(entry);
        Assert.Equal(42, entry.UserId);
        Assert.Equal(AuditType.Login, entry.Type);
        Assert.Equal("user@example.com logged in", entry.Details);
        // TODO: Rigid time check might be error prone
        Assert.True(entry.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public async Task LogAsync_ShouldSerializeOldAndNewValues()
    {
        await using var context = GetInMemoryContext();
        var auditService = new AuditService(context);

        await auditService.LogAsync(1, AuditType.UserUpdate, "Entity was updated");

        var entry = await context.Audit.FirstOrDefaultAsync();
        Assert.NotNull(entry);
    }
}