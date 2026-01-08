import type { Specialist } from './specialist'
import type { Referral } from './referral'

export interface Appointment {
  id: number
  patientId: number
  specialistId: number
  referralId: number
  startTime: Date
  endTime: Date
  remark?: string
  result?: string | null
  specialist?: Specialist
  referral?: Referral
}
