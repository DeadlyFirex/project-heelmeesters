export interface Declaration {
  id: number;

  // Patient
  patientId: number;
  patientFirstName: string;
  patientLastName: string;
  patientEmail: string;
  patientGender: number;
  patientDateOfBirth: string;

  // Appointment
  appointmentId: number;
  appointmentStartTime: string;
  appointmentEndTime: string;
  appointmentRemark: string | null;

  // Specialist
  specialistId: number;
  specialistName: string;

  // Insurer
  insurerId: number;
  insurerName: string;
  insurerPhoneNumber: string;
  insurerEmail: string;

  // Declaration
  createdAt: string;
  submittedAt: string | null;
}
