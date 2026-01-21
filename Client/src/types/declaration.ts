export interface Declaration {
  id: number;
  patientId: number;
  appointmentId: number;
  specialistId: number;
  insurerId: number;
  createdAt: string;
  submittedAt: string | null;
}
