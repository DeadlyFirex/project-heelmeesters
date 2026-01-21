namespace project_heelmeesters.Server.Models.Enums;

public enum AuditTypeEnum
{
    UserCreate = 0,
    UserRead = 1,
    UserUpdate = 2,
    UserDelete = 3,
    Login = 4,
    Logout = 5,
    FailedLogin = 6,
    PasswordChange = 7,
    RoleAssign = 8,
    RoleRemove = 9,
    Register = 10,
    FailedRegister = 11,

    EmployeeSpecialismAssign = 12,
    EmployeeSpecialismRemove = 13,

    EmployeeActivated = 14,
    EmployeeDeactivated = 15,

    SeedImport = 16,

    PatientAnonymized = 17,

    GetData = 18,

    AppointmentDelete = 19,
    AppointmentChange = 20,
    AppointmentFetch = 21,

    ResultsRead = 22,

    MedicalRecordCreate = 23,
    MedicalRecordRead = 24,

    DeclarationSubmitted = 25
}