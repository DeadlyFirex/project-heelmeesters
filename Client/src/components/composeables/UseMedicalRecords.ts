import { ref, onMounted, computed } from 'vue'
import { useRoute } from 'vue-router'
import http from '@/services/http'
import type { MedicalRecord } from '@/types/medicalrecord'
import type { Patient } from '@/types/patient'
import type { Specialist } from '@/types/specialist'

export function useMedicalRecords() {
  const route = useRoute()

  const user = JSON.parse(localStorage.getItem('user') || '{}')
  const patientId = route.query.patientId ? Number(route.query.patientId) : undefined

  const medicalRecords = ref<MedicalRecord[]>([])
  const loading = ref(true)
  const error = ref('')
  const hasAccess = ref(true)

  const selectedMonth = ref('')
  const openIds = ref<Set<number>>(new Set())

  const patients = ref<Record<number, string>>({})
  const employees = ref<Record<number, string>>({})

  async function checkAccess(patientId: number, roles: string[]): Promise<boolean> {
    if (roles.includes('PAT')) {
      return patientId === undefined || patientId === user.patientId
    }

    if (roles.includes('GP')) {
      const { data } = await http.get<Patient[]>('/employee/own/patients')
      return data.some(p => p.id === patientId)
    }

    if (roles.includes('SPEC')) {
      const { data } = await http.get<{ patientId: number }[]>(
        `/appointment/filter-by/specialist/${user.id}`
      )
      return data.some(a => a.patientId === patientId)
    }
    return false
  }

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

      let records = res.data

      if (patientId) {
        const allowed = await checkAccess(patientId, user.roles)

        if (!allowed) {
          hasAccess.value = false
          medicalRecords.value = []
          loading.value = false
          return
        }

        records = records.filter(r => r.patientId === patientId)
      }

      medicalRecords.value = records

      const patientIds = new Set<number>()
      const employeeIds = new Set<number>()

      records.forEach(r => {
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

  const availableMonths = computed(() => {
    const months = new Set<string>()
    medicalRecords.value.forEach(r => {
      const date = new Date(r.createdAt)
      months.add(`${date.getFullYear()}-${(date.getMonth() + 1).toString().padStart(2, '0')}`)
    })
    return Array.from(months)
      .sort((a, b) => b.localeCompare(a))
      .map(m => {
        const [year, month] = m.split('-')
        return { value: m, label: `${month}-${year}` }
      })
  })

  const filteredRecords = computed(() => {
    const records = !selectedMonth.value
      ? medicalRecords.value
      : medicalRecords.value.filter(r => {
        const date = new Date(r.createdAt)
        const year = date.getFullYear()
        const month = (date.getMonth() + 1).toString().padStart(2, '0')
        return selectedMonth.value === `${year}-${month}`
      })
    return [...records].sort(
      (a, b) =>
        new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
    )
  })

  const toggle = (id: number) => {
    if (openIds.value.has(id)) openIds.value.delete(id)
    else openIds.value.add(id)
  }

  const isOpen = (id: number) => openIds.value.has(id)

  onMounted(fetchMedicalRecords)

  return {
    medicalRecords,
    patients,
    employees,
    loading,
    error,
    formatDate,
    hasAccess,
    patientId,
    selectedMonth,
    availableMonths,
    filteredRecords,
    openIds,
    toggle,
    isOpen
  }
}
