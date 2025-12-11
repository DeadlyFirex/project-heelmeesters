using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models; // Waar je 'Referral' entity staat
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Services;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("api/referral")]
public class ReferralController : ControllerBase
{
    private readonly PatientsDbContext _patientsDbContext;
    private readonly EmployeesDbContext _employeesDbContext;
    private readonly ReferralsDbContext _referralsDbContext;

    public ReferralController(
        PatientsDbContext patientsDbContext, 
        EmployeesDbContext employeesDbContext,
        ReferralsDbContext referralsDbContext)
    {
        _patientsDbContext = patientsDbContext;
        _employeesDbContext = employeesDbContext;
        _referralsDbContext = referralsDbContext;
    }

    // GET /referrals/all
    [HttpGet]
    // [Authorize] // Zet dit aan als je wilt dat alleen ingelogde users dit mogen
    public async Task<ActionResult<IEnumerable<ReferralFetchResponse>>> GetReferrals()
    {
        var referrals = await _referralsDbContext.Referral
            .Select(r => new ReferralFetchResponse
                {
                   Id =  r.Id,
                   Description = r.Description,
                   PatientId = r.PatientId,
                   SpecialismId = r.SpecialismId,
                   GeneralPractitionerId = r.GeneralPractitionerId,
                   TreatmentId = r.TreatmentId,
                   CreatedAt = r.CreatedAt
                }
            ).ToListAsync();
        return Ok(referrals);
    }

    // GET /api/referral (Optioneel: om lijstjes te tonen)
    // [HttpGet]
    // public async Task<ActionResult<IEnumerable<object>>> GetAll()
    // {
    //     // Omdat data verspreid is over 2 databases, is een 'Include' (Join) lastig.
    //     // We halen de referrals op en moeten handmatig de namen erbij zoeken, 
    //     // OF we sturen alleen de IDs terug en laten de frontend de namen matchen.
    //     
    //     var referrals = await _patientsDbContext.Referrals
    //         .Select(r => new 
    //         {
    //             r.Id,
    //             r.Description,
    //             r.PatientId,
    //             r.SpecialismId,
    //             r.GeneralPractitionerId,
    //             r.TreatmentId,
    //             r.CreatedAt
    //         })
    //         .ToListAsync();
    //
    //     return Ok(referrals);
    // }
}