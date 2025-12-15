// src/types/login.ts
export interface LoginResponse {
  id: number
  email: string
  token: string
  roles: string[]
}

export interface LoginForm {
  email: string
  password: string
}
