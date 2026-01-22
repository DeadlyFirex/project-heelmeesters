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

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("appointment")]
public class AppointmentController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly IAuditService _auditService;

    public AppointmentController(
        SchemaDbContext schemaDbContext,
        IAuditService auditService)
    {
        _context = schemaDbContext;
        _auditService = auditService;
    }
    
    // POST /appointment/create
    [HttpPost]
    [Route("create")]
    public async Task<ActionResult<AppointmentFetchResponse>> CreateAppointment([FromBody] AppointmentCreateForm dto)
    {
        // Validate chosen date and time
        if (dto.StartTime < DateTime.Now)
        {
            return BadRequest(new { error = "Appointment date and time must be in the future." });
        }

        if (dto.StartTime > DateTime.Now.AddMonths(6))
        {
            return BadRequest(new { error = "Appointment date cannot be further than 6 months in the future." });
        }

        // Check for existing specialist
        var specialist = await _context.Employee
            .FirstOrDefaultAsync(u => u.Id == dto.SpecialistId);
        if (specialist == null)
        {
            return BadRequest(new { error = "Invalid specialist selected." });
        }

        // Check for existing referral
        var referral = await _context.Referral
            .Include(r => r.Appointment)
            .FirstOrDefaultAsync(u => u.Id == dto.ReferralId);
        if (referral == null)
        {
            return BadRequest(new { error = "Invalid referral selected." });
        }

        // Check if referral has already been used
        if (referral.Appointment != null)
        {
            return BadRequest(new { error = "This referral has already been used for an appointment." });
        }

        // Check for existing patient from referral
        var patientId = referral.PatientId;
        var patient = await _context.Patient
            .FirstOrDefaultAsync(u => u.Id == patientId);
        if (patient == null)
        {
            return BadRequest(new { error = "Invalid patient selected." });
        }

        // Determine appointment end time based on treatment duration
        var treatment = await _context.Treatment
            .FirstOrDefaultAsync(t => t.Id == referral.TreatmentId);
        var endTime = dto.StartTime.AddMinutes(treatment!.Duration);

        // Check for specialist availability
        var specialistAppointments = await _context.Appointment
            .Where(a => a.SpecialistId == specialist.Id)
            .ToListAsync();

        foreach (var existingAppointment in specialistAppointments)
        {
            if (dto.StartTime < existingAppointment.EndTime && endTime > existingAppointment.StartTime)
            {
                return BadRequest(new { error = "The selected specialist is not available at the chosen time." });
            }
        }

        // Check for patient availability
        var patientAppointments = await _context.Appointment
            .Where(a => a.PatientId == patient.Id)
            .ToListAsync();

        foreach (var existingAppointment in patientAppointments)
        {
            if (dto.StartTime < existingAppointment.EndTime && endTime > existingAppointment.StartTime)
            {
                return BadRequest(new { error = "The patient has another appointment at the chosen time." });
            }
        }

            var appointment = new Appointment
        {
            StartTime = dto.StartTime,
            EndTime = endTime,
            PatientId = patient.Id,
            SpecialistId = specialist.Id,
            ReferralId = referral.Id,
            Remark = dto.Remark
        };

        try
        {
            _context.Appointment.Add(appointment);
            await _context.SaveChangesAsync();
            await _auditService.LogAsync(AuditTypeEnum.UserCreate, $"Appointment created: ID {appointment.Id}, Patient {patient.Id}, Specialist {specialist.Id}");
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = "Internal server error during attempt to save the appointment." });
        }

        return Created($"/appointment/{appointment.Id}", new AppointmentFetchResponse
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            SpecialistId = appointment.SpecialistId,
            ReferralId = appointment.ReferralId,
            StartTime = appointment.StartTime,
            EndTime = appointment.EndTime,
            Remark = appointment.Remark,
            Result = appointment.Result,
            Status = appointment.Status
        });
    }

    // GET /appointment/{appointmentId}
    [HttpGet]
    [Route("{appointmentId:int}")]
    [Authorize]
    public async Task<ActionResult<AppointmentFetchResponse>> GetAppointmentById([FromRoute] int appointmentId)
    {
        // Get current user
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null)
        {
            return Unauthorized();
        }

        var appointment = await _context.Appointment
            .Include(a => a.Referral)
                .ThenInclude(r => r.Treatment)
            .Include(a => a.Patient)
                .ThenInclude(p => p.User)
            .Where(a => a.Id == appointmentId)
            .FirstOrDefaultAsync();

        if (appointment == null)
        {
            return NotFound();
        }

        // Security check: Only the specialist assigned to this appointment can view it
        // Unless the user is an administrator
        var isAdmin = currentUser.Roles.Any(r => r.Id == (int)UserRoleEnum.Admin);
        var isSpecialist = currentUser.Roles.Any(r => r.Id == (int)UserRoleEnum.Specialist);

        if (!isAdmin)
        {
            if (!isSpecialist || currentUser.Employee == null || currentUser.Employee.Id != appointment.SpecialistId)
            {
                return Forbid();
            }
        }

        var response = new AppointmentFetchResponse
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            SpecialistId = appointment.SpecialistId,
            ReferralId = appointment.ReferralId,
            StartTime = appointment.StartTime,
            EndTime = appointment.EndTime,
            Remark = appointment.Remark,
            Result = appointment.Result,
            Status = appointment.Status,
            Patient = appointment.Patient == null ? null : new PatientFetchResponse
            {
                Id = appointment.Patient.Id,
                FirstName = appointment.Patient.User?.FirstName ?? "",
                LastName = appointment.Patient.User?.LastName ?? "",
                Email = appointment.Patient.User?.Email ?? "",
                Gender = (int)(appointment.Patient.User?.Gender ?? 0),
                DateOfBirth = appointment.Patient.DateOfBirth,
                UserId = appointment.Patient.UserId,
                InsurerId = appointment.Patient.InsurerId,
                GeneralPractitionerId = appointment.Patient.GeneralPractitionerId
            },
            Referral = appointment.Referral == null ? null : new ReferralFetchResponse
            {
                Id = appointment.Referral.Id,
                Description = appointment.Referral.Description,
                CreatedAt = appointment.Referral.CreatedAt,
                PatientId = appointment.Referral.PatientId,
                GeneralPractitionerId = appointment.Referral.GeneralPractitionerId,
                TreatmentId = appointment.Referral.TreatmentId,
                Treatment = appointment.Referral.Treatment == null ? null : new TreatmentFetchResponse
                {
                    Id = appointment.Referral.Treatment.Id,
                    Description = appointment.Referral.Treatment.Description,
                    SpecialismId = appointment.Referral.Treatment.SpecialismId,
                    Duration = appointment.Referral.Treatment.Duration,
                    Cost = appointment.Referral.Treatment.Cost
                }
            }
        };

        return Ok(response);
    }

    // GET /appointment/all
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<AppointmentFetchResponse>>> GetAppointments()
    {
        return Ok(await _context.Appointment
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                PatientId = a.PatientId,
                SpecialistId = a.SpecialistId,
                ReferralId = a.ReferralId,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                Remark = a.Remark,
                Result = a.Result,
                Status = a.Status
            }).ToListAsync());
    }

    // GET /appointment/filter-by/patient/{patientId}
    [HttpGet]
    [Route("filter-by/patient/{patientId:int}")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<AppointmentFetchResponse>>> GetAppointmentByPatientId([FromRoute] int patientId)
    {
        var appointments = await _context.Appointment
            .Where(a => a.PatientId == patientId)
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                PatientId = a.PatientId,
                SpecialistId = a.SpecialistId,
                ReferralId = a.ReferralId,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                Remark = a.Remark,
                Result = a.Result,
                Status = a.Status
            }).ToListAsync();

        if (!appointments.Any())
        {
            return NotFound();
        }

        return Ok(appointments);
    }

    // GET /appointment/filter-by/specialist/{specialistId}
    [HttpGet]
    [Route("filter-by/specialist/{specialistId:int}")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<AppointmentFetchResponse>>> GetAppointmentBySpecialistId([FromRoute] int specialistId)
    {
        var appointments = await _context.Appointment
            .Where(a => a.SpecialistId == specialistId)
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                PatientId = a.PatientId,
                SpecialistId = a.SpecialistId,
                ReferralId = a.ReferralId,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                Remark = a.Remark,
                Result = a.Result,
                Status = a.Status
            }).ToListAsync();

        if (!appointments.Any())
        {
            return NotFound();
        }

        return Ok(appointments);
    }

    // PUT /appointment/{appointmentId}/complete
    [HttpPut]
    [Route("{appointmentId:int}/complete")]
    [Authorize]
    public async Task<ActionResult<AppointmentFetchResponse>> CompleteAppointment(
        [FromRoute] int appointmentId,
        [FromBody] AppointmentCompleteForm dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Result))
        {
            return BadRequest(new { error = "Result is required to complete the appointment." });
        }

        var appointment = await _context.Appointment
            .Include(a => a.Referral)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
        {
            return NotFound(new { error = "Appointment not found." });
        }

        try
        {
            appointment.Result = dto.Result ?? appointment.Result;
            _context.Appointment.Update(appointment);

            var declaration = new Declaration
            {
                PatientId = appointment.PatientId,
                AppointmentId = appointment.Id,
                SpecialistId = appointment.SpecialistId,
                InsurerId = (await _context.Patient.FindAsync(appointment.PatientId))!.InsurerId,
                CreatedAt = DateTime.UtcNow
            };
            _context.Declaration.Add(declaration);

            var declarationLine = new DeclarationLine
            {
                DeclarationId = declaration.Id,
                Declaration = declaration,
                TreatmentId = appointment.Referral!.TreatmentId,
                Description = (await _context.Treatment.FindAsync(appointment.Referral.TreatmentId))!.Description
            };
            _context.DeclarationLine.Add(declarationLine);

            await _context.SaveChangesAsync();
            await _auditService.LogAsync(AuditTypeEnum.AppointmentComplete, $"Appointment completed: ID {appointment.Id}, Patient {appointment.PatientId}, Specialist {appointment.SpecialistId}");
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = "Internal server error during attempt to complete the appointment." });
        }

        return Ok(new AppointmentFetchResponse
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            SpecialistId = appointment.SpecialistId,
            ReferralId = appointment.ReferralId,
            StartTime = appointment.StartTime,
            EndTime = appointment.EndTime,
            Remark = appointment.Remark,
            Result = appointment.Result,
            Status = appointment.Status
        });
    }

    // DELETE /appointment/{appointmentId}
    [HttpDelete]
    [Route("{appointmentId:int}")]
    [Authorize]
    public async Task<ActionResult> DeleteAppointment([FromRoute] int appointmentId)
    {
        var appointment = await _context.Appointment
            .Include(a => a.Referral)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
        {
            return NotFound();
        }

        try
        {
            if (appointment.Referral != null)
            {
                appointment.Referral.Appointment = null;
            }
            _context.Appointment.Remove(appointment);
            await _context.SaveChangesAsync();
            await _auditService.LogAsync(AuditTypeEnum.UserDelete, $"Appointment deleted: ID {appointmentId}");
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = "Internal server error during deletion." });
        }

        return NoContent();
    }
    
    // Update /appointment/{appointmentId}
    [HttpPut("{appointmentId:int}")]
    [Authorize]
    public async Task<ActionResult<AppointmentFetchResponse>> UpdateAppointment(
        [FromRoute] int appointmentId,
        [FromBody] AppointmentUpdateForm dto)
    {
        var appointment = await _context.Appointment
            .Include(a => a.Referral)
            .ThenInclude(r => r.Treatment)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);
        if (appointment == null) return NotFound();
    
    var user = await this.GetCurrentUserAsync(_context);
    var isOwnerPatient = user?.Patient?.Id == appointment.PatientId;
    var isOwnerSpecialist = user?.Employee?.Id == appointment.SpecialistId;
    if (!isOwnerPatient && !isOwnerSpecialist) return Forbid();

    if (dto.StartTime < DateTime.Now)
        return BadRequest(new { error = "Appointment must be in the future." });
    if (dto.StartTime > DateTime.Now.AddMonths(6))
        return BadRequest(new { error = "Appointment date cannot be further than 6 months in the future." });
    
    // Check if new time is the same as current time
    if (appointment.StartTime == dto.StartTime)
        return BadRequest(new { error = "De nieuwe tijd moet anders zijn dan de huidige tijd." });
    
        appointment.StartTime = dto.StartTime;
        var duration = appointment.Referral?.Treatment?.Duration ?? 0;
        appointment.EndTime = dto.StartTime.AddMinutes(duration);
    
        await _context.SaveChangesAsync();
    
        return Ok(new AppointmentFetchResponse
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            SpecialistId = appointment.SpecialistId,
            ReferralId = appointment.ReferralId,
            StartTime = appointment.StartTime,
            EndTime = appointment.EndTime,
            Remark = appointment.Remark,
            Result = appointment.Result,
            Status = appointment.Status
        });
    }
    

    // GET /appointment/own
    [HttpGet]
    [Route("own")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<PatientOwnAppointmentResponse>>> GetOwnPatientAppointments()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user?.Patient == null) return Unauthorized();

        var patientId = user.Patient.Id;

        var appointments = await _context.Appointment
            .Include(a => a.Specialist)
                .ThenInclude(s => s.User)
            .Include(a => a.Referral)
                .ThenInclude(r => r.Treatment)
            .Where(a => a.PatientId == patientId)
            .OrderBy(a => a.StartTime)
            .AsNoTracking()
            .Select(a => new PatientOwnAppointmentResponse
            {
                Id = a.Id,
                PatientId = a.PatientId,
                SpecialistId = a.SpecialistId,
                ReferralId = a.ReferralId,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                Remark = a.Remark,
                Result = a.Result,
                Status = a.Status,
                Specialist = a.Specialist != null && a.Specialist.User != null
                    ? new SpecialistInfo
                    {
                        Id = a.Specialist.Id,
                        FirstName = a.Specialist.User.FirstName,
                        LastName = a.Specialist.User.LastName
                    }
                    : null,
                Referral = a.Referral != null && a.Referral.Treatment != null
                    ? new ReferralInfo
                    {
                        Id = a.Referral.Id,
                        Treatment = new TreatmentInfo
                        {
                            Id = a.Referral.Treatment.Id,
                            Description = a.Referral.Treatment.Description
                        }
                    }
                    : null
            })
            .ToListAsync();

        return Ok(appointments);
    }
}