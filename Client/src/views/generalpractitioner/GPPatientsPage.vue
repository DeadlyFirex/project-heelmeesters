<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Huisarts" />

    <main class="flex-grow p-6 w-full max-w-6xl mx-auto">
      <!-- Zoek en filter -->
           <button
    type="button"
    @click="$router.push('/generalpractitioner/dashboard')"
    class="px-4 py-2 text-sm font-semibold
          bg-red-800 text-white
          rounded-full
          hover:bg-red-700
          transition-colors duration-200"
  >
    <- dashboard
  </button>
      <div class="flex flex-col md:flex-row justify-between mb-6 gap-4">
        <input
          v-model="searchQuery"
          type="text"
          placeholder="Zoek patiënt op naam..."
          class="w-full md:w-1/2 px-4 py-2 border rounded-lg shadow-sm focus:ring-2 focus:ring-red-900 focus:outline-none"
        />

        <select
          v-model="filterInsurer"
          class="w-full md:w-1/4 px-4 py-2 border rounded-lg shadow-sm focus:ring-2 focus:ring-red-900 focus:outline-none"
        >
          <option value="">Alle verzekeraars</option>
          <option v-for="insurer in insurers" :key="insurer.id" :value="insurer.id">
            {{ insurer.name }}
          </option>
        </select>
      </div>

      <!-- Tabel met patiënten -->
      <div class="overflow-x-auto bg-white shadow rounded-lg">
        <table class="w-full table-auto">
          <thead class="bg-red-800 text-white">
            <tr>
              <th class="px-4 py-2 text-left">Naam</th>
              <th class="px-4 py-2 text-left">Leeftijd</th>
              <th class="px-4 py-2 text-left">Geslacht</th>
              <th class="px-4 py-2 text-left">Verzekeraar</th>
            </tr>
          </thead>
          <tbody>
            <tr
              v-for="patient in filteredPatients"
              :key="patient.id"
              class="hover:bg-gray-100 transition-colors"
            >
              <td class="px-4 py-2">{{ patient.firstName }} {{ patient.lastName }}</td>
              <td class="px-4 py-2">{{ getAge(patient.dateOfBirth) }}</td>
              <td class="px-4 py-2">{{ getGender(patient.gender) }}</td>
              <td class="px-4 py-2">{{ getInsurerName(patient.insurerId) }}</td>
            </tr>
            <tr v-if="filteredPatients.length === 0">
              <td colspan="5" class="text-center py-4 text-gray-500">Geen patiënten gevonden</td>
            </tr>
          </tbody>
        </table>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import Header from '@/components/Header.vue'
import axios from 'axios'

const router = useRouter()
const patients = ref<any[]>([])
const insurers = ref<any[]>([])
const searchQuery = ref('')
const filterInsurer = ref('')

const token = JSON.parse(localStorage.getItem('user') ?? '{}').token
const headers = { Authorization: `Bearer ${token}` }
const API_BASE_URL = 'https://acc.team-h.atd.avans.nl/api'

// Ophalen van patiënten en verzekeraars
onMounted(async () => {
  try {
    const patientsRes = await axios.get(`${API_BASE_URL}/employee/own/patients`, { headers })
    patients.value = patientsRes.data

    const insurersRes = await axios.get(`${API_BASE_URL}/insurer/all`, { headers })
    insurers.value = insurersRes.data
  } catch (err) {
    console.error(err)
  }
})

// Computed: filter patiënten op zoekterm en verzekeraar
const filteredPatients = computed(() => {
  return patients.value.filter(p => {
    const matchesName = `${p.firstName} ${p.lastName}`.toLowerCase().includes(searchQuery.value.toLowerCase())
    const matchesInsurer = filterInsurer.value ? p.insurerId === Number(filterInsurer.value) : true
    return matchesName && matchesInsurer
  })
})

// Helpers
function getAge(dob: string) {
  if (!dob) return '-'
  const birth = new Date(dob)
  const today = new Date()
  let age = today.getFullYear() - birth.getFullYear()
  const m = today.getMonth() - birth.getMonth()
  if (m < 0 || (m === 0 && today.getDate() < birth.getDate())) age--
  return age
}

function getGender(genderCode: number) {
  switch(genderCode) {
    case 1: return 'Man'
    case 2: return 'Vrouw'
    default: return '-'
  }
}

function getInsurerName(id: number) {
  const insurer = insurers.value.find(i => i.id === id)
  return insurer ? insurer.name : '-'
}

function goToPatient(id: number) {
  router.push(`/patient/${id}`)
}
</script>

<style scoped>
table th, table td {
  text-align: left;
}
input, select {
  border-width: 1px;
}
</style>
