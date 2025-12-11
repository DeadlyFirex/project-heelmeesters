using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("patient")]
public class PatientController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public PatientController(
        SchemaDbContext context)
    {
        _context = context;
    }

    // GET /patient/all
    /// <summary>
    /// Fetches all patients.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="PatientFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<PatientFetchResponse>>> GetPatients()
    {
        return Ok(await _context.Patient
            .Select(u => new PatientFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName =  u.User!.LastName,
                Email = u.User!.Email,
                Gender = u.User!.Gender,
                DateOfBirth = u.DateOfBirth,
            }).ToListAsync());
    }
    
    // GET /patient/{id}
    /// <summary>
    /// Fetches a single patient by Id.
    /// </summary>
    /// <param name="id">
    /// Id of Patient to Fetch, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="PatientFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id}")]
    [Authorize]
    public async Task<ActionResult<PatientFetchResponse>> GetPatientById([FromRoute] int id)
    {
        var patient = await _context.Patient
            .Where(u => u.Id == id)
            .Select(u => new PatientFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName = u.User!.LastName,
                Email = u.User!.Email,
                Gender = u.User!.Gender,
                DateOfBirth = u.DateOfBirth,
            }).FirstOrDefaultAsync();

        if (patient == null)
        {
            return NotFound(new { Message = $"Patient with ID {id} not found." });
        }

        return Ok(patient);
    }
    // GET /patient/list
    /// <summary>
    /// Fetches a lightweight list of all patients (Id and Name) for dropdowns.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with anonymous list of patient objects </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("list")]
    // [Authorize]
    public async Task<IActionResult> GetPatientList()
    {
        var patients = await _context.Patient
            .Select(u => new 
            {
                id = u.Id,
                firstName = u.User.FirstName,
                lastName = u.User.LastName
            })
            .ToListAsync();

        return Ok(patients);
    }
}