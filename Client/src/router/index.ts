import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import LoginPage from '../views/Login.vue'
import RegisterPage from '../views/Register.vue'
import LandingPage from '../views/Landingpage.vue'
import dashboard from '../views/Auth/AuthDashboard.vue'
import specialistDashboard from '../views/Specialist/SpecialistDashboard.vue'
import agendaView from "../views/Specialist/agendaView.vue";
import BehandelingenView from "@/views/Specialist/behandelingenView.vue";
import DossiersView from "@/views/Specialist/dossiersView.vue";
const routes: Array<RouteRecordRaw> = [
  {
    path: '/',
    name: 'landingPage',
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
    component: dashboard
  },
  {
    path: '/Specialist/Dashboard',
    name: 'SpecialistDashboard',
    component: specialistDashboard,
    meta: {requiredRole: 'Specialist' }
  },
  {
    path: '/specialist/agenda',
    name: 'Agenda',
    component: agendaView,
    meta: { requiresAuth: true, requiredRole: 'Specialist' }
  },
  {
    path: '/specialist/dossiers',
    name: 'Dossiers',
    component: DossiersView,
    meta: { requiresAuth: true, requiredRole: 'Specialist' }
  },
  {
    path: '/specialist/behandelingen',
    name: 'Behandelingen',
    component: BehandelingenView,
    meta: { requiresAuth: true, requiredRole: 'Specialist' }
  }
  // Later kun je dit toevoegen:
  // {
  //   path: '/dashboard',
  //   name: 'dashboard',
  //   component: () => import('@/pages/Dashboard.vue')
  // }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
