import { reactive, ref, onMounted } from 'vue'
import axios from 'axios'
import { useRouter } from 'vue-router'

interface ReferralForm {
  patientId: number | null
  specialismId: number | null
  description: string
}

interface Patient {
  id: number
  name: string
}

interface Specialism {
  id: number
  name: string
}

export function useReferral() {
  const API_URL = 'http://localhost:55050/insurer/referral'
  const router = useRouter()

  const form = reactive<ReferralForm>({
    patientId: null,
    specialismId: null,
    description: ''
  })

  const loading = ref(false)
  const errorMessage = ref<string | null>(null)
  const successMessage = ref<string | null>(null)

  const patients = ref<Patient[]>([])
  const specialisms = ref<Specialism[]>([])

  onMounted(async () => {
    try {
      const res = await axios.get(API_URL + '/form-data')
      patients.value = res.data.patients
      specialisms.value = res.data.specialisms
    } catch (err: any) {
      console.error('Error fetching data:', err)
      errorMessage.value = 'Kon gegevens niet ophalen.'
    }
  })

  async function createReferral() {
    errorMessage.value = null
    successMessage.value = null

    if (!form.patientId) {
      errorMessage.value = 'Selecteer een patiënt.'
      return
    }
    if (!form.specialismId) {
      errorMessage.value = 'Selecteer een specialisme.'
      return
    }
    if (!form.description) {
      errorMessage.value = 'Vul een reden in.'
      return
    }

    loading.value = true

    try {
      await axios.post(API_URL, {
        patientId: form.patientId,
        specialismId: form.specialismId,
        description: form.description
      })

      successMessage.value = 'Verwijzing succesvol verstuurd!'
      form.patientId = null
      form.specialismId = null
      form.description = ''

    } catch (err: any) {
      errorMessage.value = err.response?.data?.error ?? 'Er ging iets mis.'
    } finally {
      loading.value = false
    }
  }

  return {
    form,
    loading,
    errorMessage,
    successMessage,
    createReferral,
    patients,
    specialisms
  }
}
