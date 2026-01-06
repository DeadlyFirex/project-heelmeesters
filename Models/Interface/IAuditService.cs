using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Models.Interface;

public interface IAuditService
{
    Task LogAsync(
        AuditTypeEnum actionTypeEnum,
        string? Details,
        int? UserId
    );
}