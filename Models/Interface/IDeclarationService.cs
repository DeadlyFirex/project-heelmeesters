using project_heelmeesters.Downstream.Models.Form;
using project_heelmeesters.Downstream.Models.Response;

namespace project_heelmeesters.Server.Models.Interface;

public interface IDeclarationService
{
    Task<DeclarationSubmissionResponse> SubmitAsync(
        DeclarationSubmissionForm dto);
}