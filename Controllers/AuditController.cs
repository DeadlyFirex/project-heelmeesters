using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("audit")]
public class AuditController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public AuditController(SchemaDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves all audit log entries for administrative users.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with a list of <see cref="AuditDto"/> objects </item>
    ///   <item> HTTP 401 when the user is not authenticated </item>
    ///   <item> HTTP 403 when the user is not an administrator </item>
    ///   <item> HTTP 500 on internal errors </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<AuditFetchResponse>>> GetAll()
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null)
            return Unauthorized();

        var isAdmin = currentUser.Roles.Any(r => r.Code == "ADM");
        if (!isAdmin)
            return Forbid();

        var audits = await _context.Audit
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AuditFetchResponse
            {
                Id = a.Id,
                UserId = a.UserId,
                CreatedAt = a.CreatedAt,
                TypeEnum = a.TypeEnum,
                Details = a.Details
            })
            .ToListAsync();

        return Ok(audits);
    }
}