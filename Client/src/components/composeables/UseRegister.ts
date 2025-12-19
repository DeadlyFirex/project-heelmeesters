import { reactive, ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import http from '@/services/http'

import { validateRegister } from '@/validators/RegisterValidator'
import type { RegisterForm, RegisterRole, RegisterResponse } from '@/types/register'

import type { Doctor } from '@/types/doctor'
import type { Insurer } from '@/types/insurer'

function buildPayload(form: RegisterForm, role: RegisterRole, selectedDoctor: number | null, selectedInsurer: number | null) {
  const payload: Record<string, any> = {
    firstName: form.firstName,
    lastName: form.lastName,
    email: form.email,
    password: form.password,
    gender: mapGender(form.gender)
  }

  if (role === 'Patiënt') {
    payload.dateOfBirth = form.dateOfBirth
    payload.generalPractitionerId = selectedDoctor
    payload.insurerId = selectedInsurer
  } else {
    payload.bigNumber = form.bigNumber
  }

  return payload
}

function redirectByRole(role: RegisterRole, router: ReturnType<typeof useRouter>) {
  if (role === 'Medewerker') {
    router.push('/generalpractitioner/dashboard')
  } else if (role === 'Patiënt') {
    router.push('/patient/dashboard')
  } else {
    router.push('/dashboard')
  }
}

function mapGender(gender: string): number {
  switch (gender) {
    case 'Man': return 1;     // Male
    case 'Vrouw': return 2;   // Female
    case 'Anders': return 3;  // Weird
    default: return 0;        // of throw Error
  }
}

export function useRegister() {
  function resetForm() {
    form.firstName = ''
    form.lastName = ''
    form.email = ''
    form.password = ''
    form.confirm_password = ''
    form.dateOfBirth = ''
    form.gender = ''
    form.bigNumber = ''
    selectedDoctor.value = null
    selectedInsurer.value = null
  }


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

  const roles = ['Patiënt', 'Medewerker'] as const
  const role = ref<RegisterRole>('Patiënt')

  const loading = ref(false)
  const errorMessage = ref<string | null>(null)
  const errors = reactive<{ [key: string]: string }>({})

  const doctors = ref<Doctor[]>([])
  const selectedDoctor = ref<number | null>(null)
  const insurers = ref<Insurer[]>([])
  const selectedInsurer = ref<number | null>(null)

  // Fetch doctors & insurers
  onMounted(async () => {
    try {
      const [gpRes, insurerRes] = await Promise.all([
        http.get<Doctor[]>('/employee/filter-by/gp/simple-all'),
        http.get<Insurer[]>('/insurer/simple-all')
      ])

      doctors.value = gpRes.data
      insurers.value = insurerRes.data
    } catch (err) {
      console.error(err)
      errorMessage.value = 'Kon huisartsen of verzekeraars niet ophalen.'
    }
  })

  async function register() {
    console.log('submit clicked')  // debug
    Object.keys(errors).forEach(key => delete errors[key])
    errorMessage.value = null

    // Field-specific validation
    const validationErrors = validateRegister(
      form,
      role.value,
      selectedDoctor.value,
      selectedInsurer.value
    )

    if (validationErrors) {
      Object.assign(errors, validationErrors)
      return
    }

    loading.value = true

    const endpoint =
      role.value === 'Patiënt'
        ? '/auth/register'
        : '/auth/employee/register'

    const payload = buildPayload(form, role.value, selectedDoctor.value, selectedInsurer.value)

    try {
      const res = await http.post<RegisterResponse>(endpoint, payload)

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
          specialisms: res.data.specialisms ?? []
        })
      )

    resetForm()
    redirectByRole(role.value, router)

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
    errors,
    register,
    doctors,
    selectedDoctor,
    insurers,
    selectedInsurer
  }
}
