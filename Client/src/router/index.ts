import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import LoginForm from '../views/Login.vue'
import LandingPage from '../views/Landingpage.vue'

const routes: Array<RouteRecordRaw> = [
  {
    path: '/',
    name: 'LandingPage',
    component: LandingPage
  },
    {
    path: '/login',
    name: 'login',
    component: LoginForm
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
