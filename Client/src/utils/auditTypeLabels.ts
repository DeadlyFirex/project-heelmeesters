import { AuditTypeEnum } from '@/types/enums'

export const AuditTypeLabels: Record<AuditTypeEnum, string> = {
  [AuditTypeEnum.GetData]: 'Data ophalen',

  [AuditTypeEnum.UserCreate]: 'Gebruiker aangemaakt',
  [AuditTypeEnum.UserRead]: 'Gebruiker bekeken',
  [AuditTypeEnum.UserUpdate]: 'Gebruiker aangepast',
  [AuditTypeEnum.UserDelete]: 'Gebruiker verwijderd',

  [AuditTypeEnum.Login]: 'Inloggen',
  [AuditTypeEnum.Logout]: 'Uitloggen',
  [AuditTypeEnum.FailedLogin]: 'Mislukte login',
  [AuditTypeEnum.PasswordChange]: 'Wachtwoord gewijzigd',

  [AuditTypeEnum.RoleAssign]: 'Rol toegekend',
  [AuditTypeEnum.RoleRemove]: 'Rol verwijderd',

  [AuditTypeEnum.Register]: 'Registratie',
  [AuditTypeEnum.FailedRegister]: 'Mislukte registratie',

  [AuditTypeEnum.EmployeeSpecialismAssign]: 'Specialisme toegekend',
  [AuditTypeEnum.EmployeeSpecialismRemove]: 'Specialisme verwijderd',

  [AuditTypeEnum.EmployeeActivated]: 'Medewerker geactiveerd',
  [AuditTypeEnum.EmployeeDeactivated]: 'Medewerker gedeactiveerd',

  [AuditTypeEnum.SeedImport]: 'Seed import uitgevoerd',

  [AuditTypeEnum.PatientAnonymized]: 'Patiënt geanonimiseerd',
  [AuditTypeEnum.AppointmentDelete]: 'Afspraak verwijderd',
  [AuditTypeEnum.AppointmentChange]: 'Afspraak veranderd',
  [AuditTypeEnum.AppointmentFetch]: 'Afspraak ingezien',

  [AuditTypeEnum.MedicalRecordCreate]: 'Medical record is gecreeerd',
  [AuditTypeEnum.MedicalRecordRead]: 'Medical record is ingezien',
  [AuditTypeEnum.DeclarationSubmitted] : 'Declaratie ingezien',
}
