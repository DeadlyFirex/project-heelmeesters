import { reactive, ref } from 'vue'
import axios from 'axios'
import { useRouter } from 'vue-router'

interface RegisterForm {
  firstName: string
  lastName: string
  email: string
  password: string
  confirm_password: string
  dateOfBirth: string
  gender: string
  bigNumber: string // geen optional, altijd string
}

interface RegisterResponse {
  id: string
  token: string
  specialisms?: string[]
}

export function useRegister() {
  const API_URL = 'http://localhost:8080/auth'
  const router = useRouter()

  const form = reactive<RegisterForm>({
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    confirm_password: '',
    dateOfBirth: '',
    gender: '',
    bigNumber: '' // default string
  })

  const role = ref<typeof roles[number]>('Patiënt')
  const roles = ['Patiënt', 'Medewerker'] // voeg dit toe
  const loading = ref(false)

  async function register() {
    if (form.password !== form.confirm_password) {
      alert('Wachtwoorden komen niet overeen')
      return
    }

    loading.value = true
    const endpoint = role.value === 'Patiënt' ? '/register' : '/employee/register'

    const payload: any = {
      firstName: form.firstName,
      lastName: form.lastName,
      email: form.email,
      password: form.password,
      gender: form.gender,
      dateOfBirth: form.dateOfBirth
    }
    if (role.value !== 'Patiënt') payload.bigNumber = form.bigNumber

    try {
      const res = await axios.post<RegisterResponse>(API_URL + endpoint, payload)

      localStorage.setItem(
        'user',
        JSON.stringify({
          id: res.data.id,
          firstName: form.firstName,
          lastName: form.lastName,
          email: form.email,
          role: role.value,
          bigNumber: form.bigNumber,
          token: res.data.token,
          specialisms: res.data.specialisms || []
        })
      )

      router.push('/dashboard')
    } catch (err: any) {
      console.error(err)
      alert(err.response?.data?.error ?? 'Er ging iets mis bij de registratie')
    } finally {
      loading.value = false
    }
  }

  return {
    form,
    role,
    roles,
    loading,
    register
  }
}
