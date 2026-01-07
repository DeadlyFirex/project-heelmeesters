import type { RegisterForm, RegisterRole } from '@/types/register'

type ValidationErrors = {
  [key in keyof RegisterForm]?: string
} & {
  general?: string
  doctor?: string
  insurer?: string
};

export function validateRegister(
  form: RegisterForm,
  role: RegisterRole,
  selectedDoctor: number | null,
  selectedInsurer: number | null
): ValidationErrors | null {
  const errors: ValidationErrors = {};

  // Voornaam
  if (!form.firstName.trim()) {
    errors.firstName = 'Voornaam is verplicht.';
  } else if (!/^[A-Za-z\s'-]+$/.test(form.firstName)) {
    errors.firstName = 'Voornaam mag alleen letters, spaties, apostrof of streepje bevatten.';
  }

  // Achternaam
  if (!form.lastName.trim()) {
    errors.lastName = 'Achternaam is verplicht.';
  } else if (!/^[A-Za-z\s'-]+$/.test(form.lastName)) {
    errors.lastName = 'Achternaam mag alleen letters, spaties, apostrof of streepje bevatten.';
  }

  // E-mail
  if (!form.email.trim()) {
    errors.email = 'E-mail is verplicht.';
  } else if (!/^[\w-.]+@([\w-]+\.)+[\w-]{2,4}$/.test(form.email)) {
    errors.email = 'Ongeldig e-mailadres.';
  }

  // Wachtwoord
  if (!form.password) {
    errors.password = 'Wachtwoord is verplicht.';
  } else if (form.password.length < 8) {
    errors.password = 'Wachtwoord moet minimaal 8 tekens bevatten.';
  } else if (!/[A-Z]/.test(form.password)) {
    errors.password = 'Wachtwoord moet minimaal één hoofdletter bevatten.';
  } else if (!/[!@#$%^&*(),.?":{}|<>]/.test(form.password)) {
    errors.password = 'Wachtwoord moet minimaal één speciaal teken bevatten.';
  }

  // Bevestig wachtwoord
  if (form.password !== form.confirm_password) {
    errors.confirm_password = 'Wachtwoorden komen niet overeen.';
  }

  // Geslacht
  if (!form.gender) {
    errors.gender = 'Geslacht is verplicht.';
  }

  // Medewerker: BIG nummer
  if (role === 'Medewerker') {
    if (!form.bigNumber) {
      errors.bigNumber = 'BIG nummer is verplicht.';
    } else if (!/^\d+$/.test(form.bigNumber)) {
      errors.bigNumber = 'BIG nummer mag alleen cijfers bevatten.';
    } else if (form.bigNumber.trim().length !== 11) {
      errors.bigNumber = 'BIG nummer moet 11 cijfers zijn.';
    } else {
      let sum = 0;
      for (let i = 0; i < 11; i++) {
        const digit = Number(form.bigNumber[i]);
        const weight = 10 - i;
        sum += digit * weight;
      }
      if (sum % 11 !== 0) {
        errors.bigNumber = 'BIG nummer is ongeldig.';
      }
    }
  }

  // Patiënt-specifiek
  if (role === 'Patiënt') {
    if (!form.dateOfBirth) {
      errors.dateOfBirth = 'Geboortedatum is verplicht.';
    } else if (new Date(form.dateOfBirth).getTime() > Date.now()) {
      errors.dateOfBirth = 'Geboortedatum kan niet in de toekomst liggen.';
    }

    if (!selectedDoctor) errors.doctor = 'Kies een huisarts.';
    if (!selectedInsurer) errors.insurer = 'Kies een verzekeraar.';
  }

  return Object.keys(errors).length ? errors : null;
}
