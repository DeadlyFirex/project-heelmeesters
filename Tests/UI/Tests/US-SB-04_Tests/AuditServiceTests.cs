using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Tests.Unit.Tests;

public class AuditServiceTests
{
    private readonly AuditService _auditService;
    private readonly SchemaDbContext _context;

    public AuditServiceTests()
    {
        var options = new DbContextOptionsBuilder<SchemaDbContext>()
            .UseInMemoryDatabase(databaseName: "AuditServiceTestsDb")
            .Options;

        _context = new SchemaDbContext(options);
        _auditService = new AuditService(_context);
    }

    [Fact]
    public async Task TC_SB_04_02_Audittrail_bevat_verplichte_gegevens()
    {
        // Arrange
        var userId = 1;
        var details = "Test audit log";

        // Act
        await _auditService.LogAsync(
            AuditTypeEnum.Login,
            details,
            userId
        );

        var audit = await _context.Audit.FirstOrDefaultAsync();

        // Assert
        Assert.NotNull(audit);
        Assert.Equal(userId, audit.UserId);
        Assert.Equal(details, audit.Details);
        Assert.Equal(AuditTypeEnum.Login, audit.TypeEnum);
        Assert.NotEqual(default, audit.CreatedAt);
    }
}
