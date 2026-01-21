import { ref, computed } from 'vue'
import router from '@/router'
import http from '@/services/http'

interface AppointmentFetchResponse {
  id: number
  patientId: number
  specialistId: number
  referralId: number | null
  startTime: string
  endTime: string
  remark: string | null
  result: string | null
}

interface Patient {
  id: number
  firstName: string
  lastName: string
  fullName: string
}

interface Employee {
  id: number
  firstName: string
  lastName: string
  fullName: string
}

export function useAppointmentsAdministration() {
  const appointments = ref<AppointmentFetchResponse[]>([])
  const patients = ref<Patient[]>([])
  const employees = ref<Employee[]>([])

  const patientSearch = ref('')
  const employeeSearch = ref('')

  // Pagination
  const currentPage = ref(1)
  const pageSize = 5
  const totalPages = computed(() => Math.ceil(filteredAppointments.value.length / pageSize))

  // --- Helpers ---
  const getPatientName = (id?: number) => patients.value.find(p => p.id === id)?.fullName ?? 'Unknown'
  const getEmployeeName = (id?: number) => employees.value.find(e => e.id === id)?.fullName ?? 'Unknown'

  const formatDateTime = (startIso: string, endIso: string) => {
    const start = new Date(startIso)
    const end = new Date(endIso)
    const date = start.toLocaleDateString('nl-NL', { day: '2-digit', month: '2-digit', year: 'numeric' })
    const startTime = start.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit',hour12: false })
    const endTime = end.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit', hour12: false })
    return `${date}, ${startTime} - ${endTime}`
  }

  const fetchPatients = async () => {
    try {
      const res = await http.get<Patient[]>('/patient/all')
      patients.value = res.data.map(p => ({ ...p, fullName: `${p.firstName} ${p.lastName}` }))
    } catch (err) { console.error(err) }
  }

  const fetchEmployees = async () => {
    try {
      const res = await http.get<Employee[]>('/employee/all')
      employees.value = res.data.map(e => ({ ...e, fullName: `${e.firstName} ${e.lastName}` }))
    } catch (err) { console.error(err) }
  }

  const fetchAppointments = async () => {
    try {
      const res = await http.get<AppointmentFetchResponse[]>('/administration/appointments/upcoming')
      appointments.value = [...res.data].sort((a, b) => {
        const aTime = new Date(a.startTime).getTime()
        const bTime = new Date(b.startTime).getTime()
        return aTime - bTime
      })
    } catch (err) { console.error(err) }
  }

  const deleteAppointment = async (id?: number) => {
    if (!id) return
    if (!confirm('Weet je zeker dat je deze afspraak wil verwijderen?')) return
    try {
      await http.del(`/appointment/${id}`)
      appointments.value = appointments.value.filter(a => a.id !== id)
    } catch (err) { console.error(err) }
  }

  const goToEdit = (id: number) => {
    router.push(`/administration/appointments/edit/${id}`)
  }

  const sortedAppointments = computed(() => {
    return [...appointments.value].sort((a, b) => {
      const aTime = new Date(a.startTime).getTime()
      const bTime = new Date(b.startTime).getTime()
      return aTime - bTime
    })
  })

  const filteredAppointments = computed(() =>
    sortedAppointments.value.filter(a => {
      const matchesPatient = getPatientName(a.patientId).toLowerCase().includes(patientSearch.value.toLowerCase())
      const matchesEmployee = getEmployeeName(a.specialistId).toLowerCase().includes(employeeSearch.value.toLowerCase())
      return matchesPatient && matchesEmployee
    })
  )

  const paginatedAppointments = computed(() => {
    const start = (currentPage.value - 1) * pageSize
    return filteredAppointments.value.slice(start, start + pageSize)
  })

  const nextPage = () => { if (currentPage.value < totalPages.value) currentPage.value++ }
  const prevPage = () => { if (currentPage.value > 1) currentPage.value-- }

  return {
    patientSearch,
    employeeSearch,
    appointments,
    filteredAppointments,
    paginatedAppointments,
    getPatientName,
    getEmployeeName,
    fetchPatients,
    fetchEmployees,
    fetchAppointments,
    deleteAppointment,
    goToEdit,
    currentPage,
    pageSize,
    totalPages,
    nextPage,
    prevPage,
    formatDateTime
  }
}
