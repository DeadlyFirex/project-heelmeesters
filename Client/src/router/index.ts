import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import LoginPage from '../views/Login.vue'
import RegisterPage from '../views/Register.vue'
import LandingPage from '../views/Landingpage.vue'
import dashboard from '../views/Auth/AuthDashboard.vue'
import Agenda from '@/views/Agenda.vue'
import AppointmentCreate from '@/views/AppointmentCreate.vue'
import AppointmentsConfirm from '@/views/AppointmentsConfirm.vue'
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
    path: '/appointments/create',
    name: 'create appointment',
    component: AppointmentCreate
  },
  {
    path: '/appointments/confirm',
    name: 'confirm appointment',
    component: AppointmentsConfirm
  },
  {
    path: '/agenda',
    name: 'agenda',
    component: Agenda
  },
  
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
