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
import InactiveAccount from '@/views/InactiveAccount.vue'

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

// Admin
import AdminManageRolesPage from '@/views/Admin/RoleManageView.vue'
import AdminManageEmployeePage from '@/views/Admin/EmployeeManageView.vue'
import MassImportView from '@/views/Admin/MassImportView.vue'
import AdminAnonymize from '@/views/Admin/AnonymizePatient.vue'
import AdminAudittrails from '@/views/Admin/AuditTrail.vue'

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
    meta: { requiresAuth: true, requiresActive: true  }
  },
  {
    path: '/patient/agenda',
    name: 'patient-agenda',
    component: Agenda,
    meta: { requiresAuth: true, requiredRole: "PAT"  }
  },

  /* ---------- Appointments ---------- */
  {
    path: '/appointments/create',
    name: 'appointment-create',
    component: AppointmentCreate,
    meta: { requiresAuth: true, requiredRole: "PAT" }
  },
  {
    path: '/appointments/confirm',
    name: 'appointment-confirm',
    component: AppointmentsConfirm,
    meta: { requiresAuth: true, requiredRole: "PAT" }
  },

  /* ---------- Specialist ---------- */
  {
    path: '/specialist/dashboard',
    name: 'specialist-dashboard',
    component: SpecialistDashboard,
    meta: { requiresAuth: true, requiredRole: 'SPEC', requiresActive: true  }
  },
  {
    path: '/specialist/agenda',
    name: 'specialist-agenda',
    component: SpecialistAgenda,
    meta: { requiresAuth: true, requiredRole: 'SPEC', requiresActive: true  }
  },
  {
    path: '/specialist/dossiers',
    name: 'specialist-dossiers',
    component: DossiersView,
    meta: { requiresAuth: true, requiredRole: 'SPEC', requiresActive: true  }
  },
  {
    path: '/specialist/treatments',
    name: 'specialist-treatments',
    component: TreatmentsView,
    meta: { requiresAuth: true, requiredRole: 'SPEC', requiresActive: true  }
  },

  /* ---------- General Practitioner ---------- */
  {
    path: '/generalpractitioner/dashboard',
    name: 'generalpractitioner-dashboard',
    component: GpDashboard,
    meta: { requiresAuth: true, requiredRole: 'GP', requiresActive: true  }
  },
  {
    path: '/generalpractitioner/referral',
    name: 'generalpractitioner-referral',
    component: ReferralPage,
    meta: { requiresAuth: true, requiredRole: 'GP', requiresActive: true  }
  },
    {
    path: '/generalpractitioner/patients',
    name: 'generalpractitioner-patients',
    component: GeneralPractitionerPatientsPage,
    meta: { requiresAuth: true, requiredRole: 'GP', requiresActive: true  }
  },
  {
    path: '/patient/dashboard',
    name: 'patient-dashboard',
    component: PatientDashboard,
    meta: { requiresAuth:true, requiredRole: "PAT"}

  },

  /* Administrator*/
  {
    path: '/admin/manageroles',
    name: 'admin-manageroles',
    component: AdminManageRolesPage,
    meta: { requiresAuth: true,  requiredRole: "ADM", requiresActive: true  }
  },
  {
    path: '/admin/employeemanage',
    name: 'admin-employeemanage',
    component: AdminManageEmployeePage,
    meta: { requiresAuth: true, requiredRole: "ADM", requiresActive: true  }
  },
  {
    path: '/admin/massimport',
    name: 'admin-massimport',
    component: MassImportView,
    meta: { requiresAuth: true, requiredRole: "ADM", requiresActive: true }
  },
  {
    path: '/admin/anonymize',
    name: 'admin-anonymize',
    component: AdminAnonymize,
    meta: { requiresAuth: true, requiredRole: "ADM", requiresActive: true }
  },
      {
    path: '/admin/audittrails',
    name: 'admin-audittrails',
    component: AdminAudittrails,
    meta: { requiresAuth: true, requiredRole: "ADM", requiresActive: true }
  },
  {
    path: '/inactive',
    name: 'inactive',
    component: InactiveAccount,
    meta: { requiresAuth: true,  requiresActive: false }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  const requiresAuth = to.meta.requiresAuth
  const requiresActive = to.meta.requiresActive
  const requiredRole = to.meta.requiredRole

  const userRaw = localStorage.getItem('user')
  const user = userRaw ? JSON.parse(userRaw) : null
  console.log(user)
  //  Auth
  if (requiresAuth && !user) {
    return next({ name: 'login' })
  }

  //  Active
  if (requiresActive && user && user.active === false) {
    return next({ name: 'inactive' }) // of 'inactive'
  }

  //  Role
if (requiredRole && user?.roles?.length) {
  const roleStr = String(requiredRole).toUpperCase(); // cast naar string
  const userRoles = user.roles.map((r: any) =>
    typeof r === 'string' ? r.toUpperCase() : String(r.code ?? "").toUpperCase()
  );

  // Als de gebruiker requiredRole niet heeft en geen ADM
  if (!userRoles.includes(roleStr) && !userRoles.includes("ADM")) {
    return next({ name: 'dashboard' });
  }
}


  next()
})

export default router
