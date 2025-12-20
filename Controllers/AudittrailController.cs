using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.DTO;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("audit")]
public class AudittrailController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public AudittrailController(SchemaDbContext context)
    {
        _context = context;
    }

    // GET /audit/all
    [HttpGet("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<AuditDto>>> GetAll()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null) return Unauthorized();

        var isAdmin = user.Roles.Any(r => r.Code == "ADM");
        if (!isAdmin) return Forbid();

        var audits = await _context.Audit
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AuditDto
            {
                Id = a.Id,
                userId = a.userId,
                CreatedAt = a.CreatedAt,
                TypeEnum = a.TypeEnum,
                Details = a.Details
            })
            .ToListAsync();

        return Ok(audits);
    }
}