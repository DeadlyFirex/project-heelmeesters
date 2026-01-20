﻿using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Models.Response;

public class PatientOwnAppointmentResponse
{
    public required int Id { get; set; }
    public required int PatientId { get; set; }
    public required int SpecialistId { get; set; }
    public required int ReferralId { get; set; }
    public required DateTime StartTime { get; set; }
    public required DateTime EndTime { get; set; }
    public string? Remark { get; set; }
    public string? Result { get; set; }
    public required AppointmentStatusEnum Status { get; set; }
    public SpecialistInfo? Specialist { get; set; }
    public ReferralInfo? Referral { get; set; }
}

public class SpecialistInfo
{
    public required int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}

public class ReferralInfo
{
    public required int Id { get; set; }
    public required TreatmentInfo Treatment { get; set; }
}

public class TreatmentInfo
{
    public required int Id { get; set; }
    public required string Description { get; set; }
}

