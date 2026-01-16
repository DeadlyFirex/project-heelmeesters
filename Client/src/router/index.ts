import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'

// Public pages
import LandingPage from '@/views/Landingpage.vue'
import LoginPage from '@/views/Login.vue'
import RegisterPage from '@/views/Register.vue'

// General
import Dashboard from '@/views/Auth/AuthDashboard.vue'
import Agenda from '@/views/Agenda.vue'
import ForbiddenPage from '@/views/Auth/ForbiddenPage.vue'
//import InactiveAccount from '@/views/InactiveAccount.vue'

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

// General Practitioner
import GpDashboard from '@/views/generalpractitioner/GPDashboard.vue'
import ReferralPage from '@/views/generalpractitioner/referralpage.vue'
import GeneralPractitionerPatientsPage from '@/views/generalpractitioner/GPPatientsPage.vue'
import ResultsPage from '@/views/generalpractitioner/GPResultsPage.vue'

const routes: Array<RouteRecordRaw> = [
  /* ---------- Public ---------- */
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

  /* ---------- General ---------- */
  {
    path: '/dashboard',
    name: 'dashboard',
    component: Dashboard,
    meta: { requiresAuth: true, requiresActive: false }
  },
  {
    path: '/agenda',
    name: 'agenda',
    component: Agenda,
    meta: { requiresAuth: true, requiredRoles: ['PAT', 'SPEC'], requiresActive: false }
  },
  {
    path: '/forbidden',
    name: '403',
    component: ForbiddenPage,
    meta: { requiresAuth: true, requiresActive: false }
  },
  // {
  //   path: '/inactive',
  //   name: 'inactive',
  //   component: InactiveAccount,
  //   meta: { requiresAuth: true, requiresActive: false }
  // },

  /* ---------- Patient ---------- */
  {
    path: '/patient/dashboard',
    name: 'patient-dashboard',
    component: PatientDashboard,
    meta: { requiresAuth: true, requiredRoles: ['PAT'], requiresActive: false }
  },
  {
    path: '/appointments/create',
    name: 'appointment-create',
    component: AppointmentCreate,
    meta: { requiresAuth: true, requiredRoles: ['PAT'], requiresActive: false }
  },
  {
    path: '/appointments/edit/:id',
    name: 'appointment-edit',
    component: AppointmentEdit,
    meta: { requiresAuth: true }
  },
  {
    path: '/appointments/confirm',
    name: 'appointment-confirm',
    component: AppointmentsConfirm,
    meta: { requiresAuth: true, requiredRoles: ['PAT'], requiresActive: false }
  },
  {
    path: '/medicalrecord',
    name: 'medicalrecord',
    component: MedicalRecordView,
    meta: { requiresAuth: true, requiredRoles: ['PAT', 'SPEC', 'GP'], requiresActive: true }
  },

  /* ---------- Specialist ---------- */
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
  /* ---------- General Practitioner ---------- */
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
    path: '/generalpractitioner/patients',
    name: 'generalpractitioner-patients',
    component: GeneralPractitionerPatientsPage,
    meta: { requiresAuth: true, requiredRoles: ['GP'], requiresActive: true  }
  },
  {
    path: '/generalpractitioner/patients/:id/results',
    name: 'generalpractitioner-patient-results',
    component: ResultsPage,
    meta: { requiresAuth: true, requiredRoles: ['GP'], requiresActive: true  }
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  const requiresAuth = to.meta.requiresAuth
  const requiresActive = to.meta.requiresActive
  const requiredRoles = to.meta.requiredRoles

  const userJSON = localStorage.getItem("user")
  const user = userJSON ? JSON.parse(userJSON) : null

  // Check if user is logged in
  if (requiresAuth && !user) {
    return next({ name: 'login' })
  }

  // Check if user is still active
  if (requiresActive && user && user.active === false) {
    return next({ name: 'inactive' }) // of 'inactive'
  }

  // Check if user has authorized roles
  if (requiredRoles && user && user.roles) {
    const allowedRoles = to.meta.requiredRoles as string[]

    const hasAccess = user.roles.some((role: string) =>
      allowedRoles.includes(role)
    )

    if (!hasAccess) {
      return next({ name: '403' })
    }
  }

  next()
})

export default router
