namespace project_heelmeesters.Server.Modules;

public enum DeclarationStatus
{
    Draft = 0,          // Not checked yet
    ReadyToSubmit = 1,  // Checked by administration, ready to be sent
    Submitted = 2,      // Sent to insurer
    Accepted = 3,       // Accepted by insurer
    Rejected = 4        // Rejected by insurer
}