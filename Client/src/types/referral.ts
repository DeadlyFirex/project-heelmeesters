export interface Referral{
    id: number,
    description: string,
    createdAt: Date,
    patientId: number,
    generalPractitionerId: number,
    treatmentId: number,
    specialismId: number,
    appointmentId: number
}