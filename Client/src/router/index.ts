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
import ResultsPage from '@/views/generalpractitioner/GPResultsPage.vue'

// Admin
import AdminDashboard from '@/views/admin/AdminDashboard.vue'
import AdminAudit from '@/views/admin/AdminAudit.vue'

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
    meta: { requiresAuth: true }
  },
  {
    path: '/patient/agenda',
    name: 'patient-agenda',
    component: Agenda,
    meta: { requiresAuth: true }
  },

  /* ---------- Appointments ---------- */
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

  /* ---------- Specialist ---------- */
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

  /* ---------- General Practitioner ---------- */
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
    path: '/generalpractitioner/patients/:id/results',
    name: 'generalpractitioner-patient-results',
    component: ResultsPage,
    meta: { requiresAuth: true, requiredRole: 'GP' }
  },
  {
    path: '/patient/dashboard',
    name: 'patient-dashboard',
    component: PatientDashboard
  },

  /* ---------- Admin ---------- */
  {
    path: '/admin/dashboard',
    name: 'admin-dashboard',
    component: AdminDashboard,
    meta: { requiresAuth: true, requiredRole: 'ADM' }
  },
  {
    path: '/admin/audit',
    name: 'admin-audit',
    component: AdminAudit,
    meta: { requiresAuth: true, requiredRole: 'ADM' }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
