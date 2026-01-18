using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Services;
using System.Text.Json;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Database.Models;
namespace project_heelmeesters.Server.Controllers;


[ApiController]
[Route("admin")]
public class AuditController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly IAuditService _auditService;

    public AuditController(
        SchemaDbContext schemaDbContext,
        IAuditService auditService)
    {
        _context = schemaDbContext;
        _auditService = auditService;
    }

    /// <summary>
    /// Returns all audit trail entries, newest first.
    /// </summary>
    /// <returns>
    /// <list type="bullet">
    /// <item>HTTP 200 with a list of <see cref="AuditDto"/> if successful</item>
    /// <item>HTTP 401 if not authenticated</item>
    /// <item>HTTP 403 if current user is not an Admin</item>
    /// </list>
    /// </returns>
    [HttpGet]
    [Route("audit")] // endpoint is /admin/audit
    [Authorize]
    public async Task<ActionResult<List<AuditDto>>> GetAudits()
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null)
            return Unauthorized();

        if (!currentUser.Roles.Any(r => r.Id == (int)UserRoleEnum.Admin))
            return Forbid();

        var audits = await _context.Audit
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AuditDto
            {
                Id = a.Id,
                CreatedAt = a.CreatedAt,
                TypeEnum = a.TypeEnum,
                Details = a.Details
            })
            .ToListAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.GetData,
            $"Admin {currentUser.Email} Gets Table: Audits"
        );
        return Ok(audits);
    }

    /// <summary>
    /// Retrieves a single audit record by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the audit record.</param>
    /// <returns>
    /// Returns the audit record if found.
    /// Returns 401 if the user is not authenticated.
    /// Returns 403 if the user is not an administrator.
    /// Returns 404 if the audit record does not exist.
    /// </returns>
    [HttpGet]
    [Route("audit/{id}")] // endpoint is /admin/audit
    [Authorize]
    public async Task<ActionResult<AuditDto>> GetAuditByID([FromRoute] int id)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null)
            return Unauthorized();

        if (!currentUser.Roles.Any(r => r.Id == (int)UserRoleEnum.Admin))
            return Forbid();

        var audit = await _context.Audit
            .Where(a => a.Id == id)
            .Select(a => new AuditDto
            {
                Id = a.Id,
                CreatedAt = a.CreatedAt,
                TypeEnum = a.TypeEnum,
                Details = a.Details
            })
            .FirstOrDefaultAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.GetData,
            $"Admin {currentUser.Email} retrieved audit record {id}"
        );

        if (audit == null)
            return NotFound();

        return Ok(audit);
    }
}