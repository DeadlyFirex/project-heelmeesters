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
    const primaryRole = roles[0];

    switch (primaryRole) {
      case 'SPEC':
      case 'Specialist':
        router.push('/specialist/dashboard')
        break
      case 'GP':
        router.push('/generalpractitioner/dashboard')
        break
      case 'PAT':
        router.push('/patient/dashboard')
        break
      case 'ADT':
        router.push('/administrative/dashboard')
        break
      default:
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
