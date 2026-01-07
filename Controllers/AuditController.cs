using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Response;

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

    // GET /audit/{id}
    /// <summary>
    /// Fetches a single audit log entry by Id.
    /// </summary>
    /// <param name="id">Id of Audit log entry to fetch, from route</param>
    /// <returns>
    ///     <list type="bullet">
    ///         <item>
    ///             HTTP 200 with <see cref="AuditFetchResponse"/>
    ///         </item>
    ///         <item>
    ///             HTTP 401 when the user is not authenticated
    ///         </item>
    ///         <item>
    ///             HTTP 403 when the user is not an administrator
    ///         </item>
    ///         <item>
    ///             HTTP 404 if Audit log entry with Id not found
    ///         </item>
    ///     </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<AuditFetchResponse>> GetAuditById([FromRoute] int id)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null) return Unauthorized();

        if (!currentUser.Roles.Any(r => r.Code == "ADM")) return Forbid();

        var audit = await _context.Audit
            .Where(a => a.Id == id)
            .Select(a => new AuditFetchResponse
            {
                Id = a.Id,
                UserId = a.UserId,
                CreatedAt = a.CreatedAt,
                TypeEnum = a.TypeEnum,
                Details = a.Details
            })
            .FirstOrDefaultAsync();

        if (audit == null)
        {
            return NotFound(new { Message = $"Audit log entry with ID {id} not found." });
        }

        return Ok(audit);
    }

    // GET /audit/all
    /// <summary>
    /// Retrieves all audit log entries. Access is restricted to administrators.
    /// </summary>
    /// <returns>
    ///     <list type="bullet">
    ///         <item>
    ///             HTTP 200 with a list of <see cref="AuditFetchResponse"/>
    ///             objects
    ///         </item>
    ///         <item>
    ///             HTTP 401 when the user is not authenticated
    ///         </item>
    ///         <item>
    ///             HTTP 403 when the user is not an administrator
    ///         </item>
    ///         <item>
    ///             HTTP 500 on internal errors
    ///         </item>
    ///     </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    public async Task<ActionResult<IEnumerable<AuditFetchResponse>>> GetAudits()
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null) return Unauthorized();

        if (!currentUser.Roles.Any(r => r.Code == "ADM"))
            return Forbid();

        return Ok(await _context.Audit
    .Select(a => new AuditFetchResponse
    {
        Id = a.Id,
        UserId = a.UserId,
        CreatedAt = a.CreatedAt,
        TypeEnum = a.TypeEnum,
        Details = a.Details
    })
    .ToListAsync());

    }
}
