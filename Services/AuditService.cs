using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Services
{
    public interface IAuditService
    {
        Task LogAsync(int? userId, AuditType actionType, string details);
    }

    public class AuditService : IAuditService
    {
        private readonly AuditsDbContext _context;

        public AuditService(AuditsDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(int? userId, AuditType actionType, string details)
        {
            var audit = new Audit
            {
                CreatedAt = DateTime.UtcNow,
                UserId = userId,
                Type = actionType,
                Details = details,
            };

            _context.Audit.Add(audit);
            await _context.SaveChangesAsync();
        }
    }
}
