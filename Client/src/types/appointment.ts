export interface Appointment{
    id: number,
    patientId: number,
    specialistId: number,
    referralId: number,
    startTime: Date,
    endTime: Date,
    remark: string,
    result: string | null
}
