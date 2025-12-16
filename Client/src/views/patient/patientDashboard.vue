<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Patiënt">
      <ButtonNavigation
        type="button"
        @click="$router.push('/patient/dashboard')">
          Dashboard
      </ButtonNavigation>

      <ButtonNavigation
        type="button"
        @click="$router.push('/patient/agenda')">
        Mijn agenda
      </ButtonNavigation>

      <ButtonNavigation
        type="button"
        @click="$router.push('/appointments/create')">
          Afspraak maken
      </ButtonNavigation>
    </Header>
    <main class="flex-grow p-6 w-full max-w-auto mx-auto">
      <!-- Inhoud van het dashboard komt hier -->
      <h1 class="text-2xl font-semibold mb-4">Uw afspraken</h1>
      <div class="overflow-x-auto bg-white shadow rounded-lg">
        <table class="w-full table-auto">
          <thead class="bg-red-800 text-white">
          <tr>
            <th class="px-4 py-2 text-left">Titel</th>
            <th class="px-4 py-2 text-left">Specialist</th>
            <th class="px-4 py-2 text-left">Datum</th>
            <th class="px-4 py-2 text-left">Tijd</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="appointment in appointments" :key="appointment.id" class="hover:bg-gray-100 transition-colors">
            <td class="px-4 py-2">{{ getTreatmentDescription(appointment) }}</td>
            <td class="px-4 py-2">{{ getSpecialistName(appointment) }}</td>
            <td class="px-4 py-2">{{ formatDate(appointment.startTime) }}</td>
            <td class="px-4 py-2">{{ formatTimeRange(appointment) }}</td>
          </tr>
          <tr v-if="appointments.length === 0">
            <td colspan="4" class="text-center py-4 text-gray-500">Geen afspraken gevonden</td>
          </tr>
          </tbody>
        </table>
      </div>

    </main>
  </div>
</template>

<script setup lang="ts">
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue';
import Header from '@/components/Header.vue';
import {onMounted, ref} from "vue";
import axios from "axios";

const appointments = ref<any[]>([])
const API_BASE_URL = 'http://localhost:8080'

onMounted(async () => {
  try {
    // Haal alleen afspraken op van de ingelogde patiënt
    const token = JSON.parse(localStorage.getItem('user') ?? '{}').token
    const response = await axios.get(`${API_BASE_URL}/appointment/patient/own`, {
      headers: {
        Authorization: `Bearer ${token}`
      }
    })
    appointments.value = response.data
  } catch (err) {
    console.error('Error fetching appointments:', err)
  }
})

// Helper: formatteer datum naar NL-notatie
function formatDate(dateStr: string) {
  if (!dateStr) return '-'
  try {
    const d = new Date(dateStr)
    return d.toLocaleDateString('nl-NL')
  } catch {
    return '-'
  }
}

// Helper: formatteer tijd (HH:MM)
function formatTime(dateStr: string) {
  if (!dateStr) return '-'
  try {
    const d = new Date(dateStr)
    return d.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' })
  } catch {
    return '-'
  }
}

// Helper: formatteer tijdsbereik (start - eind)
function formatTimeRange(appointment: any) {
  if (!appointment.startTime) return '-'
  const start = appointment.startTime
  const end = appointment.endTime

  const startTime = formatTime(start)
  const endTime = end ? formatTime(end) : '?'
  return `${startTime} - ${endTime}`
}

// Helper: haal specialist naam op
function getSpecialistName(appointment: any) {
  if (appointment.specialist) {
    return `${appointment.specialist.firstName || ''} ${appointment.specialist.lastName || ''}`.trim()
  }
  return '-'
}

// Helper: haal behandeling beschrijving op
function getTreatmentDescription(appointment: any) {
  if (appointment.referral?.treatment?.description) {
    return appointment.referral.treatment.description
  }
  return '-'
}
</script>
