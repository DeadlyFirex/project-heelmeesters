export interface MedicalRecord {
  id: number
  patientId: number
  employeeId: number
  createdAt: string
  description?: string
  diagnoses?: string
  medicalReports?: string
}
