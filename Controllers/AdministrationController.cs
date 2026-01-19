using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Form;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Services;

[ApiController]
[Route("administration")]
public class AdministrationController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly IUserImportService _userImportService;
    private readonly IEmployeeImportService _employeeImportService;
    private readonly IAuditService _auditService;

    public AdministrationController(
        SchemaDbContext schemaDbContext,
        IUserImportService userImportService,
        IEmployeeImportService employeeImportService,
        IAuditService auditService)
    {
        _context = schemaDbContext;
        _userImportService = userImportService;
        _employeeImportService = employeeImportService;
        _auditService = auditService;
    }

    // GET administration/appointments/upcoming
    [HttpGet]
    [Route("appointments/upcoming")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<AppointmentFetchResponse>>> GetAllFutureAppointments()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null) 
            return Unauthorized();

        //validate current user
        if (!user.Roles.Any(r => r.Id == (int) UserRoleEnum.Administration))
            return Forbid();


        var result = await _context.Appointment
            .Where(a => a.StartTime > DateTime.UtcNow)
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                PatientId = a.PatientId,
                SpecialistId = a.SpecialistId,
                ReferralId = a.ReferralId,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                Remark = a.Remark,
                Result = a.Result
            })
            .ToListAsync();

        return Ok(result);
    }
}
