using Microsoft.AspNetCore.Mvc;
using project_heelmeesters.Downstream.Models.Form;
using project_heelmeesters.Downstream.Models.Response;

[ApiController]
[Route("insurer/declaration")]
public class DeclarationController : ControllerBase
{
    [HttpPost]
    [Route("submit")]
    public ActionResult<DeclarationSubmissionResponseDownstream> Submit(
        DeclarationSubmissionForm dto)
    {

        var random = new Random();
        // Generates a random multiplier between 0.5 (50%) and 1.0 (100%)
        double multiplier = random.NextDouble() * (1.0 - 0.5) + 0.5;
        return Ok(new DeclarationSubmissionResponseDownstream
        {
            PolicyNumber = dto.PolicyNumber,
            TreatmentCode = dto.TreatmentCode,
            PaidCost = dto.Cost,
            ReimbursedCost = dto.Cost * (decimal)multiplier,
            Reason = "Accepted"
        });
    }
}