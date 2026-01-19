<template>
  <Header />
  <div class="min-h-screen flex flex-col items-center bg-gray-50 p-6">
    <h2 class="text-3xl font-bold mb-6 text-center text-gray-800">Upcoming Appointments (Admin)</h2>

    <!-- Filters -->
    <div class="flex flex-wrap gap-6 justify-center mb-8 w-full max-w-2xl">
      <div class="flex flex-col flex-1 min-w-[200px]">
        <label class="font-medium mb-2 text-gray-700">Filter by Patient</label>
        <input
          v-model="patientSearch"
          type="text"
          placeholder="Type patient name..."
          class="px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400 focus:border-blue-400"
        />
      </div>

      <div class="flex flex-col flex-1 min-w-[200px]">
        <label class="font-medium mb-2 text-gray-700">Filter by Specialist</label>
        <input
          v-model="employeeSearch"
          type="text"
          placeholder="Type specialist name..."
          class="px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400 focus:border-blue-400"
        />
      </div>
    </div>

    <!-- Appointments list -->
    <div v-if="paginatedAppointments.length > 0" class="w-full max-w-2xl space-y-4">
      <div
        v-for="appointment in paginatedAppointments"
        :key="appointment.id"
        class="bg-white rounded-xl shadow-md p-5 border border-gray-200 hover:shadow-lg transition mx-auto"
      >
        <div class="text-center text-gray-700 font-semibold mb-3 text-lg">
          {{ formatDateTime(appointment.startTime, appointment.endTime) }}
        </div>
        <div class="space-y-1 text-gray-800 text-center">
          <div><span class="font-medium">Patient:</span> {{ getPatientName(appointment.patientId) }}</div>
          <div><span class="font-medium">Specialist:</span> {{ getEmployeeName(appointment.specialistId) }}</div>
          <div v-if="appointment.remark"><span class="font-medium">Remark:</span> {{ appointment.remark }}</div>
          <div v-if="appointment.result"><span class="font-medium">Result:</span> {{ appointment.result }}</div>
        </div>
        <div class="flex justify-center gap-4 mt-3">
          <!-- Edit knop -->
          <button
            @click="goToEdit(appointment.id!)"
            class="px-3 py-1 bg-yellow-400 text-white rounded-lg hover:bg-yellow-500 transition"
          >
            Edit
          </button>

          <!-- Delete knop -->
          <button
            @click="deleteAppointment(appointment.id!)"
            class="px-3 py-1 bg-red-500 text-white rounded-lg hover:bg-red-600 transition"
          >
            Cancel
          </button>
        </div>
      </div>
    </div>

    <p v-else class="text-gray-500 text-center mt-4">No upcoming appointments.</p>

    <!-- Pagination controls -->
    <div v-if="filteredAppointments.length > pageSize" class="flex justify-center mt-8 gap-3">
      <button
        @click="prevPage"
        :disabled="currentPage === 1"
        class="px-4 py-2 bg-blue-500 text-white rounded-lg disabled:opacity-50 hover:bg-blue-600 transition"
      >
        Previous
      </button>
      <span class="px-3 py-2 text-gray-700 font-medium">{{ currentPage }} / {{ totalPages }}</span>
      <button
        @click="nextPage"
        :disabled="currentPage === totalPages"
        class="px-4 py-2 bg-blue-500 text-white rounded-lg disabled:opacity-50 hover:bg-blue-600 transition"
      >
        Next
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import Header from '@/components/Header.vue'
import { ref, computed, onMounted, watch } from 'vue'
import http from '@/services/http'
import router from '@/router'

interface AppointmentFetchResponse {
  id: number
  patientId: number
  specialistId: number
  referralId: number | null
  startTime: string
  endTime: string
  remark: string | null
  result: string | null
  patient?: { id: number; fullName: string }
  specialist?: { id: number; fullName: string }
}

interface PatientFetchResponse {
  id: number
  firstName: string
  lastName: string
  fullName?: string
}

interface EmployeeFetchResponse {
  id: number
  firstName: string
  lastName: string
  fullName?: string
}

// --- State ---
const appointments = ref<AppointmentFetchResponse[]>([])
const patients = ref<PatientFetchResponse[]>([])
const employees = ref<EmployeeFetchResponse[]>([])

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
  const startTime = start.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' })
  const endTime = end.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' })
  return `${date}, ${startTime} - ${endTime}`
}

// Delete
const deleteAppointment = async (id?: number) => {
  if (!id) return
  if (!confirm('Are you sure you want to cancel this appointment?')) return
  try {
    await http.del(`/appointment/${id}`)
    await fetchAppointments()
  } catch (err) {
    console.error('Failed to delete appointment', err)
  }
}

// Ga naar edit pagina
const goToEdit = (id: number) => {
  router.push(`/administration/appointments/edit/${id}`)
}

// --- Fetch data ---
const fetchPatients = async () => {
  try {
    const res = await http.get<PatientFetchResponse[]>('/patient/all')
    patients.value = res.data.map(p => ({ ...p, fullName: `${p.firstName} ${p.lastName}` }))
  } catch (err) { console.error(err) }
}

const fetchEmployees = async () => {
  try {
    const res = await http.get<EmployeeFetchResponse[]>('/employee/all')
    employees.value = res.data.map(e => ({ ...e, fullName: `${e.firstName} ${e.lastName}` }))
  } catch (err) { console.error(err) }
}

const fetchAppointments = async () => {
  try {
    const res = await http.get<AppointmentFetchResponse[]>('/administration/appointments/upcoming')
    appointments.value = res.data
  } catch (err) { console.error(err) }
}

// Filter & pagination
const filteredAppointments = computed(() =>
  appointments.value.filter(a => {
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

watch([patientSearch, employeeSearch], () => { currentPage.value = 1 })

onMounted(async () => {
  await Promise.all([fetchPatients(), fetchEmployees(), fetchAppointments()])
})
</script>
