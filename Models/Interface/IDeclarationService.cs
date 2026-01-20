using project_heelmeesters.Server.Models.External;
using project_heelmeesters.Server.Models.Form;

namespace project_heelmeesters.Server.Models.Interface;

public interface IDeclarationService
{
    Task<DeclarationSubmissionExternalResponse> SubmitAsync(
        DeclarationSubmissionForm dto);
}