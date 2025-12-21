import { ref, onMounted, computed, watch } from 'vue'
import axios from 'axios'

interface patientsData {
  id: number
  firstName: string
  lastName: string
}

interface patients {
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
  patientsId: number;
  treatmentId: number;
  description: string;
}

export function useReferral() {
  const API_BASE_URL = 'http://localhost:8080'
  const token = JSON.parse(localStorage.getItem('user') ?? '').token
  const headers = {Authorization: `Bearer ${token}`,}
  const patientss = ref<patients[]>([])
  const selectedpatients = ref<number | null>(null)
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
    return selectedpatients.value !== null &&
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
      const res = await axios.get(`${API_BASE_URL}/treatment/by-specialism/${specialismId}`, {headers})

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

    const body: ReferralRequest = {
      patientsId: selectedpatients.value!,
      treatmentId: selectedTreatment.value!,
      description: referralReason.value.trim()
    }

    try {
      // API call to referral/create
      await axios.post(`${API_BASE_URL}/referral/create`, body, {headers})

      submitMessage.value = 'Verwijzing succesvol opgeslagen!'

      // reset form
      selectedpatients.value = null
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
        const specialismsRes = await axios.get<Specialism[]>(`${API_BASE_URL}/specialism/all`,{ headers})
        specialisms.value = Array.isArray(specialismsRes.data) ? specialismsRes.data : []
      } catch (err: any) {
        console.error('Failed to fetch specialisms:', err?.response ?? err)
        errorMessage.value = 'Kon specialismen niet ophalen.'
        specialisms.value = []
      }
      // fetch patientss (protected endpoint) - include token if present
      try {
        const patientssRes = await axios.get(`${API_BASE_URL}/employee/own/patientss`, { headers })

        if (!Array.isArray(patientssRes.data)) {
          console.warn('/employee/own/patientss returned unexpected body:', patientssRes.data)
          patientss.value = []
        } else {
          patientss.value = patientssRes.data.map((p: patientsData) => ({
            id: p.id,
            name: `${p.firstName} ${p.lastName}`
          }))
        }
      } catch (err: any) {
        // Detailed logging to debug why patientss fetch fails
        console.error('Failed to fetch patientss:', err?.response ?? err)
        const status = err?.response?.status
        if (status === 401 || status === 403) {
          errorMessage.value = 'U bent niet aangemeld of uw sessie is verlopen. Log in en probeer opnieuw.'
        } else {
          errorMessage.value = 'Kon patiënten niet ophalen. Controleer de API of netwerkverbinding.'
        }
        patientss.value = []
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
    patientss,
    selectedpatients,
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
