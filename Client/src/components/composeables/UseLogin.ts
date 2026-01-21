import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import http from '@/services/http'
import type { LoginResponse, LoginForm } from '@/types/login'

export function useLogin() {
  const router = useRouter()
  const form = reactive<LoginForm>({
    email: '',
    password: ''
  })

  const errorMessage = ref<string | null>(null)

  function redirectByRole(roles: string[]) {
    if (roles.includes('SPEC')) {
      router.push('/specialist/dashboard')
    } else if (roles.includes('GP')) {
      router.push('/generalpractitioner/dashboard')
    } else if (roles.includes('PAT')) {
      router.push('/patient/dashboard')
    } else if (roles.includes('ADT')) {
      router.push('/administrative/dashboard')
    } else if (roles.includes('ADM')) {
      router.push('/admin/audittrails')
    } else if (roles.includes('ADT')) {
      router.push('/administration/appointments')
    } else {
      router.push('/dashboard')
    }
  }

  async function login() {
    if (!form.email || !form.password) {
      errorMessage.value = 'Vul e-mail en wachtwoord in'
      return
    }

    try {
      const { data } = await http.post<LoginResponse>('/auth/login', form)

      const roles: string[] = Array.isArray(data.roles) ? data.roles : []

      localStorage.setItem('user', JSON.stringify({
        id: data.id,
        email: data.email,
        token: data.token,
        active: data.active,
        roles
      }))

      redirectByRole(roles)
    } catch (err: any) {
      console.error(err)
      errorMessage.value = err.response?.data?.error ?? 'Er ging iets mis bij het inloggen'
    }
  }

  return { form, login, errorMessage }
}
