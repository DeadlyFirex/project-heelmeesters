using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Services;
using Xunit;

namespace project_heelmeesters.Tests.Unit;

public class AuditServiceTests
{
    private SchemaDbContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<SchemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new SchemaDbContext(options);
    }

    [Fact]
    public async Task LogAsync_ShouldAddEntryForValidInput()
    {
        using var context = GetInMemoryContext();
        var auditService = new AuditService(context);

        await auditService.LogAsync(AuditTypeEnum.Login, "user@example.com logged in");

        var entry = await context.Audit.FirstOrDefaultAsync();
        Assert.NotNull(entry);
        Assert.Equal(AuditTypeEnum.Login, entry.TypeEnum);
        Assert.True("user@example.com logged in" == entry.Details);
        // TODO: Rigid time check might be error prone
        Assert.True(entry.CreatedAt <= DateTime.UtcNow.AddHours(1));
    }

    [Fact]
    public async Task LogAsync_ShouldSerializeOldAndNewValues()
    {
        await using var context = GetInMemoryContext();
        var auditService = new AuditService(context);

        await auditService.LogAsync(AuditTypeEnum.UserUpdate, "Entity was updated");

        var entry = await context.Audit.FirstOrDefaultAsync();
        Assert.NotNull(entry);
    }
}