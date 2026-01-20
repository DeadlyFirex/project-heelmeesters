import http from './http'

export interface DeclarationCreatePayload {
  patientId: number
  appointmentId: number
  specialistId: number
  insurerId: number
  lines: Array<{
    treatmentId: number
    description: string
  }>
}

const declarationService = {
  // POST /declaration
  createDeclaration: async (payload: DeclarationCreatePayload) => {
    const response = await http.post('/declaration', payload)
    return response.data
  }
}

export default declarationService

