using Microsoft.AspNetCore.Http;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using System.Text.Json;

namespace project_heelmeesters.Server.Services
{
    public interface IAuditService
    {
        Task LogAsync(int? userId, string actionType, string entityName, string entityId, string? notes = null, object? oldValues = null, object? newValues = null);
    }

    public class AuditService : IAuditService
    {
        private readonly UsersDbContext _context;

        public AuditService(UsersDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(int? userId, string actionType, string entityName, string entityId, string? notes = null, object? oldValues = null, object? newValues = null)
        {
            var audit = new AuditTrail
            {
                Timestamp = DateTime.UtcNow,
                UserId = userId,
                ActionType = actionType,
                EntityName = entityName,
                EntityId = entityId,
                Notes = notes,
                OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
                NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null
            };

            _context.AuditTrails.Add(audit);
            await _context.SaveChangesAsync();
        }
    }
}
