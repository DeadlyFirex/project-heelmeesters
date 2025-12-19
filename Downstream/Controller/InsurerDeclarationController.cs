using Microsoft.AspNetCore.Mvc;
using project_heelmeesters.Downstream.Models.DTO;
using project_heelmeesters.Downstream.Models.Response;

[ApiController]
[Route("insurer/declaration")]
public class InsurerDeclarationController : ControllerBase
{
    [HttpPost("submit")]
    public ActionResult<InsurerDeclarationResponse> Submit(
        InsurerDeclarationRequestDto dto)
    {
        return Ok(new InsurerDeclarationResponse
        {
            PolicyNumber = dto.PolicyNumber,
            TreatmentCode = dto.TreatmentCode,
            PaidCost = dto.Cost,
            ReimbursedCost = dto.Cost,
            Reason = "Accepted"
        });
    }
}