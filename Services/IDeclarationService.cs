using project_heelmeesters.Downstream.Models.DTO;
using project_heelmeesters.Downstream.Models.Response;

namespace project_heelmeesters.Server.Services;

public interface IDeclarationService
{
    Task<DeclarationSubmissionResponse> SubmitAsync(
        DeclarationSubmissionForm dto);
}