import http from '@/services/http'
import type { Declaration } from '@/types/Declaration'
import type { DeclarationLine } from '@/types/DeclarationLine'
import type { Treatment } from '@/types/treatment'
import type { Patient } from '@/types/Patient'
import type { Employee } from '@/types/employee'
import type { Insurer } from '@/types/insurer'
import type { Appointment } from '@/types/appointment'
import { ref, onMounted } from 'vue'

export function useDeclaration() {
  const declarations = ref<Declaration[]>([])
  const declarationLines = ref<Record<number, DeclarationLine[]>>({})
  const treatments = ref<Record<number, Treatment>>({})
  const patient = ref<Record<number, Patient>>({})
  const specialist = ref<Record<number, Employee>>({})
  const insurers = ref<Record<number, Insurer>>({})
  const appointments = ref<Record<number, Appointment>>({})

  const isLoading = ref(false)
  const error = ref<string | null>(null)

  const loadDeclarationLines = async (declarationId: number) => {
    try {
      const res = await http.get<DeclarationLine[]>(`/declaration/${declarationId}/lines`)
      declarationLines.value[declarationId] = res.data
    } catch {
      declarationLines.value[declarationId] = []
    }
  }

  const loadDeclarations = async () => {
    isLoading.value = true
    error.value = null

    try {
      const res = await http.get<Declaration[]>('/declaration/all')
      declarations.value = res.data

      for (const d of declarations.value) {
        loadDeclarationLines(d.id)

        if (!patient.value[d.patientId]) {
          const res = await http.get<Patient>(`/patient/${d.patientId}`)
          patient.value[d.patientId] = res.data
        }

        if (!specialist.value[d.specialistId]) {
          const res = await http.get<Employee>(`/employee/${d.specialistId}`)
          specialist.value[d.specialistId] = res.data
        }

        if (!insurers.value[d.insurerId]) {
          const res = await http.get<Insurer>(`/insurer/${d.insurerId}`)
          insurers.value[d.insurerId] = res.data
        }

        if (!appointments.value[d.appointmentId]) {
          const res = await http.get<Appointment>(`/appointment/${d.appointmentId}`)
          appointments.value[d.appointmentId] = res.data
        }
      }
    } catch (err: any) {
      error.value =
        err?.response?.data?.message ??
        'Something went wrong while fetching the declarations.'
    } finally {
      isLoading.value = false
    }
  }

  const loadTreatments = async () => {
    const res = await http.get<Treatment[]>('/treatment/all')
    treatments.value = Object.fromEntries(res.data.map(t => [t.id, t]))
  }

  const submitDeclaration = async (id: number) => {
    await http.post(`/declaration/${id}/submit`)
    await loadDeclarations()
  }

  const formatDateTime = (v: string | null) =>
    v ? new Date(v).toLocaleString('nl-NL') : '-'

  const formatDate = (v: string | null) =>
    v ? new Date(v).toLocaleDateString('nl-NL') : '-'

  onMounted(async () => {
    await loadTreatments()
    await loadDeclarations()
  })

  return {
    declarations,
    declarationLines,
    appointments,
    treatments,
    patient,
    specialist,
    insurers,
    isLoading,
    error,
    submitDeclaration,
    formatDate,
    formatDateTime
  }
}
