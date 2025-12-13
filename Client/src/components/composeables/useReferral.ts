import { ref, onMounted, computed, watch } from 'vue'
import axios from 'axios'

interface PatientData {
  id: number
  firstName: string
  lastName: string
}

interface Patient {
  id: number
  name: string
}

interface Specialism {
  id: number
  name: string
}

interface Treatment {
  id: number
  name: string
}

interface ReferralRequest {
  patientId: number;
  treatmentId: number;
  description: string;
}

export function useReferral() {
  const API_BASE_URL = 'http://localhost:8080'

  const patients = ref<Patient[]>([])
  const selectedPatient = ref<number | null>(null)
  const loading = ref(false)
  const errorMessage = ref<string | null>(null)

  // for specialisms
  const specialisms = ref<Specialism[]>([])
  const selectedSpecialism = ref<number | null>(null)

  // for treatments
  const treatments = ref<Treatment[]>([])
  const selectedTreatment = ref<number | null>(null)
  const loadingTreatments = ref(false)

  const referralReason = ref<string>('')

  // status variables
  const isSubmitting = ref(false)
  const submitMessage = ref<string | null>(null)

  // form validation
  const isFormValid = computed(() => {
    return selectedPatient.value !== null &&
      selectedTreatment.value !== null &&
      referralReason.value.trim() !== ''
  })

  async function fetchTreatmentsBySpecialism(specialismId: number | null) {
    if (!specialismId) {
      treatments.value = []
      selectedTreatment.value = null
      return
    }

    loadingTreatments.value = true
    errorMessage.value = null

    try {
      const res = await axios.get(`${API_BASE_URL}/treatment/specialism/${specialismId}`)

      // map backend treatment data to Treatment interface
      treatments.value = res.data.map((t: any) => ({
        id: t.id,
        name: t.description
      }))

      // reset selected treatment when specialism changes
      selectedTreatment.value = null
    } catch (err: any) {
      console.error('Error fetching treatments:', err)
      errorMessage.value = 'Kon behandelingen niet ophalen voor geselecteerd specialisme.'
      treatments.value = []
      selectedTreatment.value = null
    } finally {
      loadingTreatments.value = false
    }
  }

  async function submitReferral() {
    if (!isFormValid.value) {
      submitMessage.value = 'Vul alle verplichte velden in voordat u verzendt.'
      return
    }

    isSubmitting.value = true
    submitMessage.value = null

    const data: ReferralRequest = {
      patientId: selectedPatient.value!,
      treatmentId: selectedTreatment.value!,
      description: referralReason.value.trim()
    }

    try {
      // API call to referral/create
      await axios.post(`${API_BASE_URL}/referral/create`, data)

      submitMessage.value = 'Verwijzing succesvol opgeslagen!'

      // reset form
      selectedPatient.value = null
      selectedSpecialism.value = null
      selectedTreatment.value = null
      referralReason.value = ''

    } catch (err: any) {
      console.error('Error submitting referral:', err)
      submitMessage.value = 'Verzenden mislukt: Er is een serverfout opgetreden.'
    } finally {
      isSubmitting.value = false
    }
  }

  onMounted(async () => {
    loading.value = true
    errorMessage.value = null

    try {
      // fetch list of specialisms
      try {
        const specialismsRes = await axios.get<Specialism[]>(`${API_BASE_URL}/employee/specialisms`)
        specialisms.value = Array.isArray(specialismsRes.data) ? specialismsRes.data : []
      } catch (err: any) {
        console.error('Failed to fetch specialisms:', err?.response ?? err)
        errorMessage.value = 'Kon specialismen niet ophalen.'
        specialisms.value = []
      }
      // fetch patients (protected endpoint) - include token if present
      try {
        const userJson = localStorage.getItem('user')
        const token = userJson ? (JSON.parse(userJson).token as string | undefined) : undefined
        const headers = token ? { Authorization: `Bearer ${token}` } : {}

        const patientsRes = await axios.get(`${API_BASE_URL}/employee/own/patients`, { headers })

        if (!Array.isArray(patientsRes.data)) {
          console.warn('/employee/own/patients returned unexpected body:', patientsRes.data)
          patients.value = []
        } else {
          patients.value = patientsRes.data.map((p: PatientData) => ({
            id: p.id,
            name: `${p.firstName} ${p.lastName}`
          }))
        }
      } catch (err: any) {
        // Detailed logging to debug why patients fetch fails
        console.error('Failed to fetch patients:', err?.response ?? err)
        const status = err?.response?.status
        if (status === 401 || status === 403) {
          errorMessage.value = 'U bent niet aangemeld of uw sessie is verlopen. Log in en probeer opnieuw.'
        } else {
          errorMessage.value = 'Kon patiënten niet ophalen. Controleer de API of netwerkverbinding.'
        }
        patients.value = []
      }
    } finally {
      loading.value = false
    }
  })

  // react to specialism changes
  watch(selectedSpecialism, (newVal) => {
    fetchTreatmentsBySpecialism(newVal)
  })

  return {
    patients,
    selectedPatient,
    loading,
    errorMessage,
    specialisms,
    selectedSpecialism,
    treatments,
    selectedTreatment,
    loadingTreatments,
    referralReason,
    isSubmitting,
    submitMessage,
    isFormValid,
    submitReferral
  }
}
