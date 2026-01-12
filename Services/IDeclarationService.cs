using project_heelmeesters.Downstream.Models.Form;
using project_heelmeesters.Downstream.Models.Response;

namespace project_heelmeesters.Server.Services;

public interface IDeclarationService
{
    Task<DeclarationSubmissionResponseDownstream> SubmitAsync(
        DeclarationSubmissionForm dto);
}