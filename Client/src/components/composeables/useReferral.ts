import { ref, onMounted, computed } from 'vue'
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

// Nieuwe interface voor Specialismen
interface Specialism {
  id: number
  name: string
}

interface ReferralRequest {
  patientId: number;
  specialismId: number;
  reason: string;
}

export function useReferral() {
  const API_BASE_URL = 'http://localhost:8080'

  const patients = ref<Patient[]>([])
  const selectedPatient = ref<number | null>(null)
  const loading = ref(false)
  const errorMessage = ref<string | null>(null)

  // voor specialismen
  const specialisms = ref<Specialism[]>([])
  const selectedSpecialism = ref<number | null>(null)

  const referralReason = ref<string>('')

  // NIEUW: Status variabelen voor het verzenden
  const isSubmitting = ref(false)
  const submitMessage = ref<string | null>(null)

  // NIEUW: Computed property voor formulier validatie
  const isFormValid = computed(() => {
    return selectedPatient.value !== null &&
      selectedSpecialism.value !== null &&
      referralReason.value.trim() !== ''
  })
  async function submitReferral() {
    if (!isFormValid.value) {
      submitMessage.value = 'Vul alle verplichte velden in voordat u verzendt.'
      return
    }

    isSubmitting.value = true
    submitMessage.value = null

    const data: ReferralRequest = {
      patientId: selectedPatient.value!,
      specialismId: selectedSpecialism.value!,
      reason: referralReason.value.trim()
    }

    try {
      // API call naar het C# endpoint (API-route is "api/referral")
      await axios.post(`${API_BASE_URL}/api/referral`, data)

      submitMessage.value = 'Verwijzing succesvol opgeslagen!'

      // Optioneel: Formulier resetten na succes
      selectedPatient.value = null
      selectedSpecialism.value = null
      referralReason.value = ''

    } catch (err: any) {
      console.error('Error submitting referral:', err)
      // Controleer op een serverfout
      submitMessage.value = 'Verzenden mislukt: Er is een serverfout opgetreden. Controleer de API logs.'

    } finally {
      isSubmitting.value = false
    }
  }

  onMounted(async () => {
    loading.value = true
    errorMessage.value = null

    try {
      // Start beide fetches parallel
      const [patientsRes, specialismsRes] = await Promise.all([
        axios.get<PatientData[]>(`${API_BASE_URL}/patient/list`),
        axios.get<Specialism[]>(`${API_BASE_URL}/employee/specialisms`)
      ])

      // Verwerk Patiënten
      patients.value = patientsRes.data.map(p => ({
        id: p.id,
        name: `${p.firstName} ${p.lastName}`
      }))

      // Verwerk Specialismen
      specialisms.value = specialismsRes.data

    } catch (err: any) {
      console.error('Error fetching data:', err)
      errorMessage.value = 'Kon alle vereiste lijsten (patiënten/specialismen) niet ophalen. Serverfout.'
    } finally {
      loading.value = false
    }
  })

  return {
    patients,
    selectedPatient,
    loading,
    errorMessage,
    specialisms,
    selectedSpecialism,
    referralReason,
    isSubmitting,
    submitMessage,
    isFormValid,
    submitReferral
  }
}
