import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import LoginPage from '../views/Login.vue'
import RegisterPage from '../views/Register.vue'
import LandingPage from '../views/Landingpage.vue'
import dashboard from '../views/Auth/AuthDashboard.vue'
import InsurerDashboard from '../views/Insurer/insurerDashboard.vue'
import Referralpage from "../views/Insurer/referralpage.vue";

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
    path: '/insurer/Dashboard',
    name: 'insurerDashboard',
    component: InsurerDashboard
  },
  {
    path: '/insurer/referral',
    name: 'referralPage',
    component: Referralpage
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
