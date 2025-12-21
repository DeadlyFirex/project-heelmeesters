export interface Declaration {
  id: number;

  // patients
  patientId: number;

  // Appointment
  appointmentId: number;

  // Specialist
  specialistId: number;

  // Insurer
  insurerId: number;

  // Timestamps
  createdAt: string;
  submittedAt: string | null;
}
