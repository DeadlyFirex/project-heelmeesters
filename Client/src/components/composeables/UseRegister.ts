import { reactive, ref, onMounted } from 'vue'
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
  bigNumber: string
  generalPractitionerId?: number
  insurerId?: number
}

interface RegisterResponse {
  id: number
  email: string
  token: string
  specialisms?: string[]
}

interface Doctor {
  id: number
  name: string
}

interface Insurer {
  id: number
  name: string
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
    bigNumber: ''
  })

  const roles = ['Patiënt', 'Medewerker']
  const role = ref<typeof roles[number]>('Patiënt')

  const loading = ref(false)
  const errorMessage = ref<string | null>(null)

  const doctors = ref<Doctor[]>([])
  const selectedDoctor = ref<number | null>(null)
  const insurers = ref<Insurer[]>([])
  const selectedInsurer = ref<number | null>(null)

  // Fetch doctors & insurers
  onMounted(async () => {
    try {
      const [gpRes, insurerRes] = await Promise.all([
        axios.get<Doctor[]>('http://localhost:8080/employee/general-practitioners'),
        axios.get<Insurer[]>('http://localhost:8080/employee/insurers')
      ])
      doctors.value = gpRes.data
      insurers.value = insurerRes.data
    } catch (err: any) {
      console.error('Error fetching data:', err)
      errorMessage.value = 'Kon huisartsen of verzekeraars niet ophalen.'
    }
  })

  async function register() {
    errorMessage.value = null

    // Basic validations
    if (form.password !== form.confirm_password) {
      errorMessage.value = 'Wachtwoorden komen niet overeen'
      return
    }

    if (role.value === 'Patiënt') {
      if (!selectedDoctor.value) {
        errorMessage.value = 'Kies een huisarts.'
        return
      }
      if (!selectedInsurer.value) {
        errorMessage.value = 'Kies een verzekeraar.'
        return
      }
    }

    loading.value = true
    const endpoint = role.value === 'Patiënt' ? '/register' : '/employee/register'

    const payload: any = {
      firstName: form.firstName,
      lastName: form.lastName,
      email: form.email,
      password: form.password,
      gender: form.gender
    }

    if (role.value === 'Patiënt') {
      payload.dateOfBirth = form.dateOfBirth
      payload.generalPractitionerId = selectedDoctor.value
      payload.insurerId = selectedInsurer.value
    } else {
      payload.bigNumber = form.bigNumber
    }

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
      errorMessage.value =
        err.response?.data?.error ?? 'Er ging iets mis bij de registratie'
    } finally {
      loading.value = false
    }
  }

  return {
    form,
    role,
    roles,
    loading,
    errorMessage,
    register,
    doctors,
    selectedDoctor,
    insurers,
    selectedInsurer
  }
}
