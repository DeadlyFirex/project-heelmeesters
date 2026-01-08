import http from './http'
import type { Appointment } from '../types/appointment'

export interface AppointmentCompletePayload {
  result?: string
}

const appointmentService = {
  // GET /appointment/{appointmentId}
  getAppointmentById: async (appointmentId: number): Promise<Appointment> => {
    const response = await http.get<Appointment>(`/appointment/${appointmentId}`)
    return response.data
  },

  // GET /appointment/filter-by/specialist/{specialistId}
  getAppointmentsBySpecialist: async (specialistId: number): Promise<Appointment[]> => {
    const response = await http.get<Appointment[]>(`/appointment/filter-by/specialist/${specialistId}`)
    return response.data
  },

  // PUT /appointment/{appointmentId}/complete
  completeAppointment: async (appointmentId: number, payload: AppointmentCompletePayload): Promise<Appointment> => {
    const response = await http.put<Appointment>(`/appointment/${appointmentId}/complete`, payload)
    return response.data
  }
}

export default appointmentService
