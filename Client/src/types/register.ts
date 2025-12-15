export interface RegisterForm {
  firstName: string
  lastName: string
  email: string
  password: string
  confirm_password: string
  dateOfBirth: string
  gender: string
  bigNumber: string
  generalPractitionerId?: number
  insurerId?: number
}

export interface RegisterResponse {
  id: number
  email: string
  token: string
  specialisms?: string[]
}

export type RegisterRole = 'Patiënt' | 'Medewerker'
