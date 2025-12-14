namespace project_heelmeesters.Server.Models.Enums;

public static class DeclarationStatus
{
    public const string NotSubmitted = "Nog niet ingediend";
    public const string Submitted = "Ingediend";
    public const string Approved = "Goedgekeurd";
    public const string Rejected = "Afgekeurd";

    public static readonly string[] All =
    {
        NotSubmitted,
        Submitted,
        Approved,
        Rejected
    };
}