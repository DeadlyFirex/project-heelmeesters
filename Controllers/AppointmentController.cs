using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Form;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("appointments")]
public class AppointmentController : ControllerBase
{
    private readonly PatientsDbContext _patientsDbContext;
    private readonly EmployeesDbContext _employeesDbContext;
    private readonly AppointmentsDbContext _appointmentsDbContext;
    private readonly ReferralsDbContext _referralsDbContext;

    public AppointmentController(
        PatientsDbContext patientsDbContext,
        EmployeesDbContext employeesDbContext,
        AppointmentsDbContext appointmentsDbContext,
        ReferralsDbContext referralsDbContext)
    {
        _patientsDbContext = patientsDbContext;
        _employeesDbContext = employeesDbContext;
        _appointmentsDbContext = appointmentsDbContext;
        _referralsDbContext = referralsDbContext;
    }

    // GET /appointments/all
    [HttpGet]
    [Route("all")]
    public async Task<ActionResult<IEnumerable<AppointmentFetchResponse>>> GetAppointments()
    {
        var appointments = await _appointmentsDbContext.Appointment
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                start = a.StartTime,
                end = a.EndTime,
                Remark = a.Remark,
                PatientId = a.PatientId,
                SpecialistId = a.SpecialistId,
            }).ToListAsync();
        return Ok(appointments);
    }

    // GET /appointments/patient/{patientId}
    [HttpGet]
    [Route("patient/{patientId:int}")]
    public async Task<ActionResult<AppointmentFetchResponse>> GetAppointmentByPatientId([FromRoute] int patientId)
    {
        var appointments = await _appointmentsDbContext.Appointment
            .Where(a => a.PatientId == patientId)
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                start = a.StartTime,
                end = a.EndTime,
                Remark = a.Remark,
                PatientId = a.PatientId,
                SpecialistId = a.SpecialistId,
            }).ToListAsync();
        if (appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments);
    }

    // GET /appointments/specialist/{specialistId}
    [HttpGet]
    [Route("specialist/{specialistId:int}")]
    public async Task<ActionResult<AppointmentFetchResponse>> GetAppointmentBySpecialistId([FromRoute] int specialistId)
    {
        var appointments = await _appointmentsDbContext.Appointment
            .Where(a => a.SpecialistId == specialistId)
            .Select(a => new AppointmentFetchResponse
            {
                Id = a.Id,
                start = a.StartTime,
                end = a.EndTime,
                Remark = a.Remark,
                PatientId = a.PatientId,
                SpecialistId = a.SpecialistId,
            }).ToListAsync();
        if (appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments);
    }

    // POST /appointments/create
    [HttpPost]
    [Route("create")]
    public async Task<ActionResult> CreateAppointment([FromBody] AppointmentCreationForm dto)
    {
        // Check for existing specialist
        var specialist = await _employeesDbContext.Employee
            .FirstOrDefaultAsync(u => u.Id == dto.SpecialistId);

        if (specialist == null)
        {
            return BadRequest(new { error = "Invalid specialist selected." });
        }

        // Check for existing patient
        var patient = await _patientsDbContext.Patient
            .FirstOrDefaultAsync(u => u.Id == dto.PatientId);

        if (patient == null)
        {
            return BadRequest(new { error = "Invalid patient selected." });
        }

        var appointment = new Appointment
        {
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            PatientId = patient.Id,
            SpecialistId = specialist.Id,
            Remark = dto.Remark
        };

        try
        {
            // Add appointment to db
            _appointmentsDbContext.Appointment.Add(appointment);
            await _appointmentsDbContext.SaveChangesAsync();
        }

        catch (Exception)
        {
            return StatusCode(500, new { error = "Internal server error during attempt to save the appointment." });
        }
        return Ok();
    }
}