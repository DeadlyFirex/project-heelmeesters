using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project_heelmeesters.Downstream.Models.DTO;
using project_heelmeesters.Downstream.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("insurer/declaration")]
public class InsurerDeclarationController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public InsurerDeclarationController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // POST /insurer/declaration/submit
    [HttpPost("submit")]
    [Authorize]
    public async Task<ActionResult<InsurerDeclarationResponse>> SubmitToInsurer(
        [FromBody] InsurerDeclarationRequestDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/declaraties",
            dto
        );

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode(
                (int)response.StatusCode,
                "Insurer rejected the declaration"
            );
        }

        var insurerResponse =
            await response.Content.ReadFromJsonAsync<InsurerDeclarationResponse>();

        return Ok(insurerResponse);
    }
}