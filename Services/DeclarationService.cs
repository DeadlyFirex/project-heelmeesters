using project_heelmeesters.Downstream.Models.Form;
using project_heelmeesters.Downstream.Models.Response;
using project_heelmeesters.Server.Models.Interface;

namespace project_heelmeesters.Server.Services;

public class DeclarationService : IDeclarationService
{
    private readonly HttpClient _http;

    public DeclarationService(HttpClient http)
    {
        _http = http;
    }

    public async Task<DeclarationSubmissionResponseDownstream> SubmitAsync(
        DeclarationSubmissionForm dto)
    {
        var response = await _http.PostAsJsonAsync(
            "/insurer/declaration/submit",
            dto
        );

        response.EnsureSuccessStatusCode();

        return (await response.Content
            .ReadFromJsonAsync<DeclarationSubmissionResponseDownstream>())!;
    }
}