using Humanizer;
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
[Route("medicalRecord")]
public class MedicalRecordController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly IAuditService _auditService;

    public MedicalRecordController(SchemaDbContext schemaDbContext, IAuditService auditService)
    {
        _context = schemaDbContext;
        _auditService = auditService;
    }

    //  Get /medical_record/all
    /// <summary>
    /// gets all medical records
    /// </summary>
    /// <param name="dto">
    /// Object of Class <see cref="..."/>
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///     <item> HTTP 200 with return of fields </item> 
    ///     <item> HTTP 204 on succesfull but no content </item>
    ///     <item> HTTP 403 on forbidden acces denied </item>
    ///     <item> HTTP 404 on not found </item> 
    ///     <item> HTTP 500 on internal errors </item> 
    ///   </list>
    /// </returns>

    /*
    [HttpGet]
    [Route("own")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<MedicalRecordFetchResponse>>> GetOwnMedicalRecords()
    {
        // here comes the endpoint for getting own medicalrecords
        // so here you need to validate what type of user the user is and add the medicalrecords to a list, if they have more than 1 role
        // use getcurrentuser to get the user and with that see what the role is and what medicalrecords they can see
        // a patient only sees his own records
        // a GP only sees records of his own patients
        // a specialist only sees records of patients he has had an appointment with
        // and if someone is a patient and a gp or specialist he sees both his patients and his own
        // also add auditservice here
    }
    */

    // GET /medicalRecord/own
    [HttpGet]
    [Route("own")]
    [Authorize]

    public async Task<ActionResult<IEnumerable<MedicalRecordFetchResponse>>> GetOwnMedicalRecords()
    {
        // get current user
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null) return Unauthorized();

        // validate current user
        var isPatient = user.Roles.Any(r => r.Id == (int)UserRoleEnum.Patient);
        var isGp = user.Roles.Any(r => r.Id == (int)UserRoleEnum.Gp);
        var isSpecialist = user.Roles.Any(r => r.Id == (int)UserRoleEnum.Specialist);

        if (!isPatient && !isGp && !isSpecialist)
            return Forbid();

        // build query based on role
        var query = _context.MedicalRecord.AsQueryable();

        if (isPatient)
            query = query.Where(mr => mr.Patient.Id == user.Id);
        else if (isGp)
            query = query.Where(mr => mr.Patient.GeneralPractitionerId == user.Id);
        else if (isSpecialist)
            query = query.Where(mr => _context.Appointment.Any(a => a.PatientId == mr.PatientId && a.SpecialistId == user.Id));

        // execute query and project to response DTO
        var medicalRecords = await query
            .Select(a => new MedicalRecordFetchResponse
            {
                Id = a.Id,
                PatientId = a.PatientId,
                EmployeeId = a.EmployeeId,
                CreatedAt = a.CreatedAt,
                Diagnoses = a.Diagnoses,
                MedicalReports = a.MedicalReports,
                Description = a.Description
            }).ToListAsync();

        if (medicalRecords == null)
        {
            return NotFound();
        }

        foreach (var record in medicalRecords)
        {
            await _auditService.LogAsync(AuditTypeEnum.MedicalRecordRead,
                $"User {user.Id} read medical record {record.Id} for patient {record.PatientId}"
            );
        }

        return Ok(medicalRecords);       
    }
    

    // POST /medicalRecord/create
    [HttpPost]
    [Route("create")]
    [Authorize]
    public async Task<ActionResult<MedicalRecordFetchResponse>> CreateMedicalRecord ([FromBody] MedicalRecordCreateForm dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // get current user
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null) 
            return Unauthorized();

        //validate current user
        if (!user.Roles.Any(r => 
            r.Id == (int) UserRoleEnum.Gp || 
            r.Id == (int) UserRoleEnum.Specialist ))
            return Forbid();

        //validate if patient exists
        var patient = await _context.Patient.FirstOrDefaultAsync(u => u.Id == dto.PatientId);
        if (patient == null)
            return BadRequest(new { error = "Patient not found" });

        //validate if patient is Gp's own patient or specialist had an appointment with patient
        if (!(patient.GeneralPractitionerId == user.Id || 
            await _context.Appointment.AnyAsync(u => u.PatientId == dto.PatientId && u.SpecialistId == user.Id)))
            return Forbid();

        // validate the input
        if (string.IsNullOrWhiteSpace(dto.Description) &&
            string.IsNullOrWhiteSpace(dto.Diagnoses) &&
            string.IsNullOrWhiteSpace(dto.MedicalReports))            
            return BadRequest( new {error = "not all 3 fields can be empty"});

        // create medical record
        var medicalRecord = new MedicalRecord
        {
            PatientId = dto.PatientId,
            EmployeeId = user.Id,
            CreatedAt = DateTime.UtcNow,
            Diagnoses = dto.Diagnoses,
            MedicalReports = dto.MedicalReports,
            Description = dto.Description
        };

        _context.MedicalRecord.Add(medicalRecord);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.MedicalRecordCreate,
            $"Medical record {medicalRecord.Id} created for patient {patient.Id} by employee {user.Id}"
        );

        // return response with code
        return Created($"/medicalRecord/{medicalRecord.Id}", new MedicalRecordFetchResponse
        {
            Id = medicalRecord.Id,
            PatientId = medicalRecord.PatientId,
            EmployeeId = medicalRecord.EmployeeId,
            CreatedAt = medicalRecord.CreatedAt,
            Diagnoses = medicalRecord.Diagnoses,
            MedicalReports = medicalRecord.MedicalReports,
            Description = medicalRecord.Description,
        });
    }
}