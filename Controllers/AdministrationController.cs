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
        await _auditService.LogAsync(AuditTypeEnum.UserRead, $"User {user.Id} fetched all future appointments.");

        return Ok(result);
    }

    // PUT /administration/update/{appointmentId}
    // Wijzig een afspraak als administratiemedewerker
    [HttpPut("update/{appointmentId:int}")]
    [Authorize]
    public async Task<ActionResult<AppointmentFetchResponse>> AdminUpdateAppointment(
        [FromRoute] int appointmentId,
        [FromBody] AppointmentUpdateForm dto)
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null)
            return Forbid();

        if (user?.Roles.All(r => r.Id != (int)UserRoleEnum.Administration) == true)
            return Forbid();

        var appointment = await _context.Appointment
            .Include(a => a.Referral)!.ThenInclude(r => r!.Treatment)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null) 
            return NotFound();

        // Validatie van nieuwe datum/tijd
        if (dto.StartTime < DateTime.Now)
            return BadRequest(new { error = "Appointment must be in the future." });
        if (dto.StartTime > DateTime.Now.AddMonths(6))
            return BadRequest(new { error = "Appointment date cannot be further than 6 months in the future." });

        // Controleer of nieuwe tijd anders is dan huidige tijd
        if (appointment.StartTime == dto.StartTime)
            return BadRequest(new { error = "De nieuwe tijd moet anders zijn dan de huidige tijd." });

        // --- Sla oude waarden op vóór update ---
        var oldStartTime = appointment.StartTime;
        var oldEndTime = appointment.EndTime;
        var oldRemark = appointment.Remark;

        // Update start & endtijd
        appointment.StartTime = dto.StartTime;
        var duration = appointment.Referral?.Treatment?.Duration ?? 0;
        appointment.EndTime = dto.StartTime.AddMinutes(duration);

        appointment.Remark = dto.Remark;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(AuditTypeEnum.UserUpdate,
            $"User {user!.Id} updated appointment {appointment.Id}: " +
            $"StartTime {oldStartTime:O} -> {appointment.StartTime:O}, " +
            $"EndTime {oldEndTime:O} -> {appointment.EndTime:O}, " +
            $"Remark '{oldRemark}' -> '{appointment.Remark}'");

        return Ok(new AppointmentFetchResponse
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            SpecialistId = appointment.SpecialistId,
            ReferralId = appointment.ReferralId,
            StartTime = appointment.StartTime,
            EndTime = appointment.EndTime,
            Remark = appointment.Remark,
            Result = appointment.Result
        });
    }
    
    // GET /administration/appointments/{appointmentId}
    [HttpGet("appointments/{appointmentId:int}")]
    [Authorize]
    public async Task<ActionResult<AppointmentFetchResponse>> GetAppointmentById([FromRoute] int appointmentId)
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null)
            return Unauthorized();

        // Controleer of gebruiker admin is
        if (!user.Roles.Any(r => r.Id == (int)UserRoleEnum.Administration))
            return Forbid();

        var appointment = await _context.Appointment
            .Include(a => a.Referral)
            .Include(a => a.Patient)
            .Include(a => a.Specialist)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return NotFound();

        await _auditService.LogAsync(AuditTypeEnum.UserRead,
            $"User {user.Id} fetched appointment {appointment.Id} details.");

        return Ok(new AppointmentFetchResponse
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            SpecialistId = appointment.SpecialistId,
            ReferralId = appointment.ReferralId,
            StartTime = appointment.StartTime,
            EndTime = appointment.EndTime,
            Remark = appointment.Remark,
            Result = appointment.Result
        });
    }

}
