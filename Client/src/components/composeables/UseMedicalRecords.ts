import { ref, onMounted } from 'vue'
import http from '@/services/http'
import type { MedicalRecord } from '@/types/medicalrecord'
import type { Patient } from '@/types/patient'
import type { Specialist } from '@/types/specialist'

export function useMedicalRecords() {
  const medicalRecords = ref<MedicalRecord[]>([])
  const loading = ref(true)
  const error = ref('')

  const patients = ref<Record<number, string>>({})
  const employees = ref<Record<number, string>>({})

  function formatDate(date: string) {
    return new Date(date).toLocaleDateString('nl-NL')
  }

  const fetchPatient = async (id: number) => {
    if (patients.value[id]) return

    const res = await http.get<Patient>(`/patient/${id}`)
    patients.value[id] = `${res.data.firstName} ${res.data.lastName}`
  }

  const fetchEmployee = async (id: number) => {
    if (employees.value[id]) return

    const res = await http.get<Specialist>(`/employee/${id}`)
    employees.value[id] = `${res.data.firstName} ${res.data.lastName}`
  }

  const fetchMedicalRecords = async () => {
    try {
      loading.value = true

      const res = await http.get<MedicalRecord[]>(
        '/medicalRecord/own'
      )

      medicalRecords.value = res.data

      const patientIds = new Set<number>()
      const employeeIds = new Set<number>()

      res.data.forEach(r => {
        patientIds.add(r.patientId)
        employeeIds.add(r.employeeId)
      })

      await Promise.all([
        ...Array.from(patientIds).map(fetchPatient),
        ...Array.from(employeeIds).map(fetchEmployee)
      ])
    } catch (e) {
      console.error(e)
      error.value = 'Failed to load medical records'
    } finally {
      loading.value = false
    }
  }

  onMounted(fetchMedicalRecords)

  return {
    medicalRecords,
    patients,
    employees,
    loading,
    error,
    formatDate
  }
}
