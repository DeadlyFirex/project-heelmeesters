import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'

// Public pages
import LandingPage from '@/views/Landingpage.vue'
import LoginPage from '@/views/Login.vue'
import RegisterPage from '@/views/Register.vue'

// General
import Dashboard from '@/views/Auth/AuthDashboard.vue'
import Agenda from '@/views/Agenda.vue'
import InactiveAccount from '@/views/InactiveAccount.vue'
import ForbiddenPage from '@/views/Auth/ForbiddenPage.vue'

// Patient
import PatientDashboard from '@/views/patient/patientDashboard.vue'
import AppointmentCreate from '@/views/AppointmentCreate.vue'
import AppointmentEdit from '@/views/AppointmentEdit.vue'
import AppointmentsConfirm from '@/views/AppointmentsConfirm.vue'
import MedicalRecordView from '@/views/MedicalRecordView.vue'

// Specialist
import SpecialistDashboard from '@/views/Specialist/SpecialistDashboard.vue'
import TreatmentsView from '@/views/Specialist/treatmentsView.vue'
import DossiersView from '@/views/Specialist/dossiersView.vue'
import MedicalRecordCreate from '@/views/MedicalRecordCreate.vue'
import PatientsPage from '@/views/PatientsPage.vue'

// General Practitioner
import GpDashboard from '@/views/generalpractitioner/GPDashboard.vue'
import ReferralPage from '@/views/generalpractitioner/referralpage.vue'
import ResultsPage from '@/views/generalpractitioner/GPResultsPage.vue'

// Admin
import AdminManageRolesPage from '@/views/Admin/RoleManageView.vue'
import AdminManageEmployeePage from '@/views/Admin/EmployeeManageView.vue'
import MassImportView from '@/views/Admin/MassImportView.vue'
import AdminAnonymize from '@/views/Admin/AnonymizePatient.vue'
import AdminAudittrails from '@/views/Admin/AuditTrail.vue'

//Administration
import AppointmentManage from '@/views/Administration/AppointmentManage.vue'
import AppointmentEditAdministration from '@/views/Administration/AppointmentEditAdministration.vue'
// Administrative
import AdministrativeDashboard from '@/views/administrative/AdministrativeDashboard.vue'
import DeclarationsList from '@/views/administrative/DeclarationsList.vue'

const routes: Array<RouteRecordRaw> = [
// Public
  {
    path: '/',
    name: 'landing',
    component: LandingPage
  },
  {
    path: '/login',
    name: 'login',
    component: LoginPage
  },
  {
    path: '/register',
    name: 'register',
    component: RegisterPage
  },

// General
  {
    path: '/dashboard',
    name: 'dashboard',
    component: Dashboard,
    meta: { requiresAuth: true, requiresActive: true  }
  },
  {
    path: '/agenda',
    name: 'agenda',
    component: Agenda,
    meta: { requiresAuth: true, requiredRoles: ['PAT', 'SPEC'], requiresActive: true }
  },
  {
    path: '/forbidden',
    name: '403',
    component: ForbiddenPage,
    meta: { requiresAuth: true, requiresActive: false }
  },
  {
    path: '/inactive',
    name: 'inactive',
    component: InactiveAccount,
    meta: { requiresAuth: true, requiresActive: false }
  },

// Patient
  {
    path: '/patient/dashboard',
    name: 'patient-dashboard',
    component: PatientDashboard,
    meta: { requiresAuth: true, requiredRoles: ['PAT'], requiresActive: true }
  },
  {
    path: '/appointments/create',
    name: 'appointment-create',
    component: AppointmentCreate,
    meta: { requiresAuth: true, requiredRoles: ['PAT'], requiresActive: true }
  },
  {
    path: '/appointments/edit/:id',
    name: 'appointment-edit',
    component: AppointmentEdit,
    meta: { requiresAuth: true, requiredRoles: ['PAT'], requiresActive: true }
  },
  {
    path: '/appointments/confirm',
    name: 'appointment-confirm',
    component: AppointmentsConfirm,
    meta: { requiresAuth: true, requiredRoles: ['PAT'], requiresActive: true }
  },
  {
    path: '/medicalrecord',
    name: 'medicalrecord',
    component: MedicalRecordView,
    meta: { requiresAuth: true, requiredRoles: ['PAT', 'SPEC', 'GP'], requiresActive: true }
  },

// Specialist
  {
    path: '/specialist/dashboard',
    name: 'specialist-dashboard',
    component: SpecialistDashboard,
    meta: { requiresAuth: true, requiredRoles: ['SPEC'], requiresActive: true  }
  },
  {
    path: '/specialist/dossiers',
    name: 'specialist-dossiers',
    component: DossiersView,
    meta: { requiresAuth: true, requiredRoles: ['SPEC'], requiresActive: true  }
  },
  {
    path: '/specialist/treatments',
    name: 'specialist-treatments',
    component: TreatmentsView,
    meta: { requiresAuth: true, requiredRoles: ['SPEC'], requiresActive: true  }
  },
  {
    path: '/medicalrecord/create',
    name: 'medicalrecord-create',
    component: MedicalRecordCreate,
    meta: { requiresAuth: true, requiredRoles: ['SPEC', 'GP'], requiresActive: true }
  },
  {
    path: '/patients',
    name: 'patients',
    component: PatientsPage,
    meta: { requiresAuth: true, requiredRoles: ['SPEC', 'GP'], requiresActive: true }
  },

// General Practitioner
  {
    path: '/generalpractitioner/dashboard',
    name: 'generalpractitioner-dashboard',
    component: GpDashboard,
    meta: { requiresAuth: true, requiredRoles: ['GP'], requiresActive: true  }
  },
  {
    path: '/generalpractitioner/referral',
    name: 'generalpractitioner-referral',
    component: ReferralPage,
    meta: { requiresAuth: true, requiredRoles: ['GP'], requiresActive: true  }
  },
  {
    path: '/patient/dashboard',
    name: 'patient-dashboard',
    component: PatientDashboard,
    meta: { requiresAuth:true, requiredRoles: ["PAT"], requiresActive: true}

  },

//  Administrator
  {
    path: '/admin/manageroles',
    name: 'admin-manageroles',
    component: AdminManageRolesPage,
    meta: { requiresAuth: true,  requiredRoles: ["ADM"], requiresActive: true  }
  },
  {
    path: '/admin/employeemanage',
    name: 'admin-employeemanage',
    component: AdminManageEmployeePage,
    meta: { requiresAuth: true, requiredRoles: ["ADM"], requiresActive: true  }
  },
  {
    path: '/admin/massimport',
    name: 'admin-massimport',
    component: MassImportView,
    meta: { requiresAuth: true, requiredRoles: ["ADM"], requiresActive: true }
  },
  {
    path: '/admin/anonymize',
    name: 'admin-anonymize',
    component: AdminAnonymize,
    meta: { requiresAuth: true, requiredRoles: ["ADM"], requiresActive: true }
  },
  {
    path: '/admin/audittrails',
    name: 'admin-audittrails',
    component: AdminAudittrails,
    meta: { requiresAuth: true, requiredRoles: ["ADM"], requiresActive: true }
  },
  {
    path: '/generalpractitioner/patients/:id/results',
    name: 'generalpractitioner-patient-results',
    component: ResultsPage,
    meta: { requiresAuth: true, requiredRoles: ['GP'], requiresActive: true  }
  },
  {
    path: '/administration/appointments',
    name: 'administration-appointments',
    component: AppointmentManage,
    meta: { requiresAuth: true, requiredRoles: ['ADT'], requiresActive: true  }
  },
  {
  path: '/administration/appointments/edit/:id',
  name: 'AdminEditAppointment',
  component: AppointmentEditAdministration,
  meta: { requiresAuth: true, requiredRoles: ['ADT'], requiresActive: true   }
  },

// Administrative
  {
    path: '/administrative/dashboard',
    name: 'administrative-dashboard',
    component: AdministrativeDashboard,
    meta: { requiresAuth: true, requiredRole: 'ADT' }
  },
  {
    path: '/administrative/declarations',
    name: 'administrative-declarations',
    component: DeclarationsList,
    meta: { requiresAuth: true, requiredRole: 'ADT' }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  const requiresAuth = to.meta.requiresAuth as boolean | undefined
  const requiresActive = to.meta.requiresActive as boolean | undefined
  const requiredRoles = to.meta.requiredRoles as string[] | undefined

  const userRaw = localStorage.getItem('user')
  const user = userRaw ? JSON.parse(userRaw) : null

  if (requiresAuth && !user) {
    return next({ name: 'login' })
  }

  if (requiresActive && user && user.active === false) {
    return next({ name: 'inactive' })
  }

  if (requiredRoles && user?.roles?.length) {
    const userRoles = user.roles.map((r: any) =>
      typeof r === 'string'
        ? r.toUpperCase()
        : String(r.code ?? '').toUpperCase()
    )

    const hasRequiredRole =
      (userRoles.includes('ADM') && to.path.startsWith('/admin')) ||
      requiredRoles.some(role =>
        userRoles.includes(role.toUpperCase())
      )

    if (!hasRequiredRole) {
      return next({ name: '403' })
    }
  }
  next()
})

export default router

