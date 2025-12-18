import type { RegisterForm, RegisterRole } from '@/types/register'

export function validateRegister(
  form: RegisterForm,
  role: RegisterRole,
  selectedDoctor: number | null,
  selectedInsurer: number | null
): string | null {

  if (!/^[A-Za-z\s'-]+$/.test(form.firstName)) {
    return 'Voornaam mag alleen letters, spaties, apostrof of streepje bevatten.'
  }

  if (!/^[A-Za-z\s'-]+$/.test(form.lastName)) {
    return 'Achternaam mag alleen letters, spaties, apostrof of streepje bevatten.'
  }

  if (!form.email.trim()) {
    return 'E-mail is verplicht.'
  }

  if (!/^[\w-.]+@([\w-]+\.)+[\w-]{2,4}$/.test(form.email)) {
    return 'Ongeldig e-mailadres.'
  }

  if (!form.password) {
    return 'Wachtwoord is verplicht.'
  }

  if (form.password.length < 8) {
    return 'Wachtwoord moet minimaal 8 tekens bevatten.'
  }

  if (!/[A-Z]/.test(form.password)) {
    return 'Wachtwoord moet minimaal één hoofdletter bevatten.'
  }

  if (!/[!@#$%^&*(),.?":{}|<>]/.test(form.password)) {
    return 'Wachtwoord moet minimaal één speciaal teken bevatten.'
  }

  if (form.password !== form.confirm_password) {
    return 'Wachtwoorden komen niet overeen.'
  }

  if (!form.gender) {
    return 'Geslacht is verplicht.'
  }

  if (form.bigNumber && !/^\d+$/.test(form.bigNumber)) {
    return 'BigNumber mag alleen cijfers bevatten.'
  }

  if (role === 'Patiënt') {
    if (!selectedDoctor) {
      return 'Kies een huisarts.'
    }

    if (!selectedInsurer) {
      return 'Kies een verzekeraar.'
    }

    if (!form.dateOfBirth) {
      return 'Geboortedatum is verplicht.'
    }

    if (new Date(form.dateOfBirth).getTime() > Date.now()) {
      return 'Geboortedatum kan niet in de toekomst liggen.'
    }
  }

  return null
}
