import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import axios from 'axios'

const API_URL = "http://localhost:8080/auth"

export function useLogin() {
  const router = useRouter()
  const form = reactive({
    email: '',
    password: ''
  })
  const errorMessage = ref<string | null>(null)

  async function login() {
    if (!form.email || !form.password) {
      //if something goes wrong with login, errormessage will be sent to vue component
      errorMessage.value = "Vul e-mail en wachtwoord in"
      return
    }

    try {
      const res = await axios.post(`${API_URL}/login`, {
        email: form.email,
        password: form.password
      })
      console.log(res)
      // add id and email and token to localhost

      // Zorg dat roles altijd een array van strings is
  const roles: string[] = Array.isArray(res.data.roles)
    ? res.data.roles
    : Array.isArray(res.data.Roles)
      ? res.data.Roles
      : []

  // Opslaan in localStorage met correcte casing
  const user = {
    id: res.data.Id || res.data.id,
    email: res.data.Email || res.data.email,
    token: res.data.Token || res.data.token,
    roles: roles
  }
  localStorage.setItem('user', JSON.stringify(user))

  // Role-based redirect
  if (roles.includes('SPEC') || roles.includes('Specialist')) {
    router.push('/specialist/dashboard')
  } else if (roles.includes('GP')) {
    router.push('/generalpractitioner/dashboard')
  } else if(roles.includes('PAT')) {
    router.push('patient/dashboard')
  } else {
    router.push('/dashboard')
  }

    } catch (err: any) {
      console.error(err)
      errorMessage.value =
        err.response?.data?.error ?? 'Er ging iets mis bij het inloggen'    }
  }

  return { form, login, errorMessage }
}
