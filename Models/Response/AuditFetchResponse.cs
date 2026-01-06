using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Models.Response;

public class AuditFetchResponse
{
    public required int Id { get; set; }
    public int? UserId { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required AuditTypeEnum TypeEnum { get; set; }
    public required string Details { get; set; } = string.Empty;
}