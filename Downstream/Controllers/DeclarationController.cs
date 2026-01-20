using Microsoft.AspNetCore.Mvc;
using project_heelmeesters.Downstream.Database.Contexts;
using project_heelmeesters.Downstream.Database.Models;
using project_heelmeesters.Downstream.Models.Form;
using project_heelmeesters.Downstream.Models.Response;

namespace project_heelmeesters.Downstream.Controllers;

[ApiController]
[Route("insurer/declaration")]
public class DeclarationController : ControllerBase
{
    SchemaDbContext _dbContext;
    
    public DeclarationController(SchemaDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    [HttpPost]
    [Route("submit")]
    public async Task<ActionResult<DeclarationSubmissionResponse>> Submit(
        DeclarationSubmissionForm dto)
    {
        var reimbursedCosts = dto.Cost * (decimal)(new Random().NextDouble() * (1.0 - 0.5) + 0.5);
            
        await _dbContext.Declaration.AddAsync(new Declaration
        {
            PolicyNumber = dto.PolicyNumber,
            TreatmentCode = dto.TreatmentCode,
            SubmittedCost = (double) dto.Cost,
            CoveredCost = (double) reimbursedCosts,
            SubmissionDate = DateTime.UtcNow,
            Remark = "Accepted"
        });
        
        await _dbContext.SaveChangesAsync();
        
        return Ok(new DeclarationSubmissionResponse
        {
            PolicyNumber = dto.PolicyNumber,
            TreatmentCode = dto.TreatmentCode,
            PaidCost = dto.Cost,
            ReimbursedCost = dto.Cost * (decimal)(new Random().NextDouble() * (1.0 - 0.5) + 0.5),
            Reason = "Accepted"
        });
    }
}