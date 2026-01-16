export interface MedicalRecord {
  Id: number
  PatientId: number
  EmployeeId: number
  CreatedAt: string
  Description?: string
  Diagnoses?: string
  MedicalReports?: string
}
