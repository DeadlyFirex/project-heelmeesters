using Microsoft.AspNetCore.Mvc;
using project_heelmeesters.Downstream.Models;

namespace project_heelmeesters.Downstream.Controllers;

[ApiController]
[Route("declaraties")]
public class DeclarationsController : ControllerBase
{
    [HttpPost]
    public ActionResult<DeclarationResponse> Post([FromBody] DeclarationRequest dto)
    {
        if (dto == null ||
            string.IsNullOrWhiteSpace(dto.Polisnummer) ||
            string.IsNullOrWhiteSpace(dto.Behandelcode) ||
            dto.Bedrag <= 0)
        {
            return BadRequest(new { error = "Ongeldige invoer." });
        }

        var response = new DeclarationResponse
        {
            Polisnummer = dto.Polisnummer,
            Behandelcode = dto.Behandelcode,
            BedragIngediend = dto.Bedrag,
            BedragVergoed = dto.Bedrag,
            Reden = "polisvoorwaarde"
        };

        return Ok(response);
    }
}
