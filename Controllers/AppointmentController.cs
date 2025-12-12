using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Form;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("appointment")]
public class AppointmentController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public AppointmentController(
        SchemaDbContext schemaDbContext)
    {
        _context = schemaDbContext;
    }

    // GET /appointment/all
    [HttpGet]
    [Route("all")]
    public async Task<ActionResult<IEnumerable<AppointmentFetchResponse>>> GetAppointments()
    {
        var appointments = await _context.Appointment
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                start = a.StartTime,
                end = a.EndTime,
                Remark = a.Remark,
                PatientId = a.PatientId,
                PatientName = a.Patient!.User!.FirstName + " " + a.Patient!.User!.LastName,
                SpecialistId = a.SpecialistId,
                SpecialistName = a.Specialist!.User!.FirstName + " " + a.Specialist!.User!.LastName,
                ReferralId = a.ReferralId,
                ReferralDescription = a.Referral!.Description,
                TreatmentDescription = a.Referral!.Treatment!.Description,
            }).ToListAsync();
        return Ok(appointments);
    }

    // GET /appointment/{appointmentId} 
    [HttpGet]
    [Route("{appointmentId:int}")]
    public async Task<ActionResult<AppointmentFetchResponse>> GetAppointmentById([FromRoute] int appointmentId)
    {
        var appointment = await _context.Appointment
            .Where(a => a.Id == appointmentId)
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                start = a.StartTime,
                end = a.EndTime,
                Remark = a.Remark,
                PatientId = a.PatientId,
                PatientName = a.Patient!.User!.FirstName + " " + a.Patient!.User!.LastName,
                SpecialistId = a.SpecialistId,
                SpecialistName = a.Specialist!.User!.FirstName + " " + a.Specialist!.User!.LastName,
                ReferralId = a.ReferralId,
                ReferralDescription = a.Referral!.Description,
                TreatmentDescription = a.Referral!.Treatment!.Description,
            }).FirstOrDefaultAsync();
        if (appointment == null)
        {
            return NotFound();
        }
        return Ok(appointment);
    }

    // GET /appointment/patient/{patientId}
    [HttpGet]
    [Route("patient/{patientId:int}")]
    public async Task<ActionResult<AppointmentFetchResponse>> GetAppointmentByPatientId([FromRoute] int patientId)
    {
        var appointments = await _context.Appointment
            .Where(a => a.PatientId == patientId)
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                start = a.StartTime,
                end = a.EndTime,
                Remark = a.Remark,
                PatientId = a.PatientId,
                PatientName = a.Patient!.User!.FirstName + " " + a.Patient!.User!.LastName,
                SpecialistId = a.SpecialistId,
                SpecialistName = a.Specialist!.User!.FirstName + " " + a.Specialist!.User!.LastName,
                ReferralId = a.ReferralId,
                ReferralDescription = a.Referral!.Description,
                TreatmentDescription = a.Referral!.Treatment!.Description,
            }).ToListAsync();
        if (appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments);
    }

    // GET /appointment/specialist/{specialistId}
    [HttpGet]
    [Route("specialist/{specialistId:int}")]
    public async Task<ActionResult<AppointmentFetchResponse>> GetAppointmentBySpecialistId([FromRoute] int specialistId)
    {
        var appointments = await _context.Appointment
            .Where(a => a.SpecialistId == specialistId)
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                start = a.StartTime,
                end = a.EndTime,
                Remark = a.Remark,
                PatientId = a.PatientId,
                PatientName = a.Patient!.User!.FirstName + " " + a.Patient!.User!.LastName,
                SpecialistId = a.SpecialistId,
                SpecialistName = a.Specialist!.User!.FirstName + " " + a.Specialist!.User!.LastName,
                ReferralId = a.ReferralId,
                ReferralDescription = a.Referral!.Description,
                TreatmentDescription = a.Referral!.Treatment!.Description,
            }).ToListAsync();
        if (appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments);
    }

    // POST /appointment/create
    [HttpPost]
    [Route("create")]
    public async Task<ActionResult> CreateAppointment([FromBody] AppointmentCreationForm dto)
    {
        // Check for existing specialist
        var specialist = await _context.Employee
            .FirstOrDefaultAsync(u => u.Id == dto.SpecialistId);

        if (specialist == null)
        {
            return BadRequest(new { error = "Invalid specialist selected." });
        }

        // Check for existing patient
        var patient = await _context.Patient
            .FirstOrDefaultAsync(u => u.Id == dto.PatientId);

        if (patient == null)
        {
            return BadRequest(new { error = "Invalid patient selected." });
        }

        // Check for existing, unused referral
        var referral = await _context.Referral
            .FirstOrDefaultAsync(u => u.Id == dto.ReferralId);

        var appointmentsWithReferral = await _context.Appointment
            .Where(a => a.ReferralId == dto.ReferralId)
            .ToListAsync();

        if (referral == null || appointmentsWithReferral != null)
        {
            return BadRequest(new { error = "Invalid referral selected." });
        }

        // Determine appointment end time based on treatment duration
        var treatment = await _context.Treatment
            .FirstOrDefaultAsync(t => t.Id == referral.TreatmentId);
        var endTime = dto.StartTime.AddMinutes(treatment!.Duration);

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
            // Add appointment to db
            _context.Appointment.Add(appointment);
            await _context.SaveChangesAsync();
        }

        catch (Exception)
        {
            return StatusCode(500, new { error = "Internal server error during attempt to save the appointment." });
        }
        return Ok();
    }
}