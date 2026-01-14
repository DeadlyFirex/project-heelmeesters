import type { Specialist } from './specialist'
import type { Referral } from './referral'

export interface Appointment {
  id: number
  patientId: number
  specialistId: number
  referralId: number
  startTime: string
  endTime: string
  remark?: string
  result?: string | null
  specialist?: Specialist
  referral?: Referral
}
