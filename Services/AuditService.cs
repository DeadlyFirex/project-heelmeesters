using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;

namespace project_heelmeesters.Server.Services;

public class AuditService : IAuditService
{
    private readonly SchemaDbContext _context;

    public AuditService(SchemaDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(AuditTypeEnum actionTypeEnum, string details, int? UserId)
    {
        var audit = new Audit
        {
            CreatedAt = DateTime.UtcNow,
            TypeEnum = actionTypeEnum,
            Details = details,
            UserId = UserId
        };

        _context.Audit.Add(audit);
        await _context.SaveChangesAsync();
    }
}
