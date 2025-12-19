using System.Net.Http;
using System.Net.Http.Json;
using project_heelmeesters.Downstream.Models.DTO;
using project_heelmeesters.Downstream.Models.Response;

namespace project_heelmeesters.Server.Services;

public class InsurerDeclarationService : IInsurerDeclarationService
{
    private readonly HttpClient _http;

    public InsurerDeclarationService(HttpClient http)
    {
        _http = http;
    }

    public async Task<InsurerDeclarationResponse> SubmitAsync(
        InsurerDeclarationRequestDto dto)
    {
        var response = await _http.PostAsJsonAsync(
            "/insurer/declaration/submit",
            dto
        );

        response.EnsureSuccessStatusCode();

        return (await response.Content
            .ReadFromJsonAsync<InsurerDeclarationResponse>())!;
    }
}