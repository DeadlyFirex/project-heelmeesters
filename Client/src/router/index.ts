import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'

// Public pages
import LandingPage from '@/views/Landingpage.vue'
import LoginPage from '@/views/Login.vue'
import RegisterPage from '@/views/Register.vue'

// General
import Dashboard from '@/views/Auth/AuthDashboard.vue'
import Agenda from '@/views/Agenda.vue'
import AppointmentCreate from '@/views/AppointmentCreate.vue'
import AppointmentsConfirm from '@/views/AppointmentsConfirm.vue'

// Patient
import PatientDashboard from '@/views/patient/patientDashboard.vue'

// Specialist
import SpecialistDashboard from '@/views/Specialist/SpecialistDashboard.vue'
import SpecialistAgenda from '@/views/Specialist/agendaView.vue'
import TreatmentsView from '@/views/Specialist/treatmentsView.vue'
import DossiersView from '@/views/Specialist/dossiersView.vue'

// General Practitioner
import GpDashboard from '@/views/generalpractitioner/GPDashboard.vue'
import ReferralPage from '@/views/generalpractitioner/referralpage.vue'
import GeneralPractitionerPatientsPage from '@/views/generalpractitioner/GPPatientsPage.vue'

// Administrative
import AdministrativeDashboard from '@/views/administrative/AdministrativeDashboard.vue'
import DeclarationsList from '@/views/administrative/DeclarationsList.vue'

const routes: Array<RouteRecordRaw> = [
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
  {
    path: '/dashboard',
    name: 'dashboard',
    component: Dashboard,
    meta: { requiresAuth: true }
  },
  {
    path: '/patient/agenda',
    name: 'patient-agenda',
    component: Agenda,
    meta: { requiresAuth: true }
  },
  {
    path: '/appointments/create',
    name: 'appointment-create',
    component: AppointmentCreate,
    meta: { requiresAuth: true }
  },
  {
    path: '/appointments/confirm',
    name: 'appointment-confirm',
    component: AppointmentsConfirm,
    meta: { requiresAuth: true }
  },
  {
    path: '/specialist/dashboard',
    name: 'specialist-dashboard',
    component: SpecialistDashboard,
    meta: { requiresAuth: true, requiredRole: 'Specialist' }
  },
  {
    path: '/specialist/agenda',
    name: 'specialist-agenda',
    component: SpecialistAgenda,
    meta: { requiresAuth: true, requiredRole: 'Specialist' }
  },
  {
    path: '/specialist/dossiers',
    name: 'specialist-dossiers',
    component: DossiersView,
    meta: { requiresAuth: true, requiredRole: 'Specialist' }
  },
  {
    path: '/specialist/treatments',
    name: 'specialist-treatments',
    component: TreatmentsView,
    meta: { requiresAuth: true, requiredRole: 'Specialist' }
  },
  {
    path: '/generalpractitioner/dashboard',
    name: 'generalpractitioner-dashboard',
    component: GpDashboard,
    meta: { requiresAuth: true, requiredRole: 'GP' }
  },
  {
    path: '/generalpractitioner/referral',
    name: 'generalpractitioner-referral',
    component: ReferralPage,
    meta: { requiresAuth: true, requiredRole: 'GP' }
  },
  {
    path: '/generalpractitioner/patients',
    name: 'generalpractitioner-patients',
    component: GeneralPractitionerPatientsPage,
    meta: { requiresAuth: true, requiredRole: 'GP' }
  },
  {
    path: '/patient/dashboard',
    name: 'patient-dashboard',
    component: PatientDashboard,
    meta: { requiresAuth: true, requiredRole: 'PAT' }
  },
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

export default router
