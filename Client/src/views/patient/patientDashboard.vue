<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Patiënt"  :roles="user.roles">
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
      <div
        v-if="showToast"
        class="mb-4 bg-green-600 text-white text-sm px-4 py-2 rounded shadow"
        role="status"
        aria-live="polite"
      >
        {{ toastMessage }}
      </div>
      <h1 class="text-2xl font-semibold mb-4">Uw afspraken</h1>
      <div class="overflow-x-auto bg-white shadow rounded-lg">
        <table class="w-full table-auto">
          <thead class="bg-red-800 text-white">
          <tr>
            <th class="px-4 py-2 text-left">Titel</th>
            <th class="px-4 py-2 text-left">Specialist</th>
            <th class="px-4 py-2 text-left">Datum</th>
            <th class="px-4 py-2 text-left">Tijd</th>
            <th class="px-4 py-2 text-left"></th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="appointment in appointments" :key="appointment.id" class="hover:bg-gray-100 transition-colors">
            <td class="px-4 py-2">{{ getTreatmentDescription(appointment) }}</td>
            <td class="px-4 py-2">{{ getSpecialistName(appointment) }}</td>
            <td class="px-4 py-2">{{ formatDate(appointment.startTime) }}</td>
            <td class="px-4 py-2">{{ formatTimeRange(appointment) }}</td>
            <td class="px-4 py-2 flex items-center gap-3">
              <button
                type="button"
                @click="openCancelModal(appointment)"
                class="px-3 py-1 text-sm font-medium text-white bg-red-800 rounded-full hover:bg-red-700 transition-colors duration-200 disabled:opacity-60"
                :disabled="isCancelling"
              >
                Annuleer
              </button>
              <button
                type="button"
                class="px-3 py-1 text-sm font-medium text-black border-2 border-red-800 rounded-full hover:bg-red-100 transition-colors duration-200"
                @click="$router.push(`/appointments/edit/${appointment.id}`)"
              >
                Afspraak verzetten
              </button>
            </td>
          </tr>
          <tr v-if="appointments.length === 0">
            <td colspan="5" class="text-center py-4 text-gray-500">Geen afspraken gevonden</td>
          </tr>
          </tbody>
        </table>
      </div>
    </main>

    <div
      v-if="showConfirm"
      class="fixed inset-0 bg-black/40 flex items-center justify-center z-50"
      role="dialog"
      aria-modal="true"
    >
      <div class="bg-white rounded-lg shadow-lg w-full max-w-md p-6">
        <h2 class="text-lg font-semibold mb-2">Afspraak annuleren</h2>
        <p class="mb-6">Weet u het zeker dat u deze afspraak wilt annuleren?</p>
        <div class="flex justify-end gap-3">
          <button
            type="button"
            class="px-4 py-2 rounded-full border-gray-300 text-gray-700 hover:bg-gray-100"
            @click="closeCancelModal"
            :disabled="isCancelling"
          >
            Nee
          </button>
          <button
            type="button"
            class="px-4 py-2 rounded-full bg-red-800 text-white hover:bg-red-700 disabled:opacity-60"
            @click="confirmCancel"
            :disabled="isCancelling"
          >
            {{ isCancelling ? 'Bezig...' : 'Ja, annuleren' }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue';
import Header from '@/components/Header.vue';
import { usePatient } from '@/components/composeables/UsePatient'
import { onMounted } from 'vue';
import http from '@/services/http';

import { type Employee } from '@/types/employee';
import { type Referral } from '@/types/referral';
import { type Treatment } from '@/types/treatment';
import { type Specialism } from '@/types/specialism';
import { type Appointment } from '@/types/appointment';

const user = JSON.parse(localStorage.getItem("user") ?? "[]")


function notify(message: string, timeoutMs = 3000) {
  toastMessage.value = message
  showToast.value = true
  setTimeout(() => { showToast.value = false }, timeoutMs)
}
onMounted(async () => {
  const employeesResponse = await http.get<Employee[]>('/employee/all');
  const employees = employeesResponse.data;
  localStorage.setItem('employees', JSON.stringify(employees));
  try {
    // Haal alleen afspraken op van de ingelogde patiënt
    const token = JSON.parse(localStorage.getItem('user') ?? '{}').token
    const response = await axios.get(`${API_BASE_URL}/appointment/patient/own`, {
      headers: {
        Authorization: `Bearer ${token}`
      }
    })
    appointments.value = response.data

    // Check if we came back from a successful edit
    const urlParams = new URLSearchParams(window.location.search)
    if (urlParams.get('updated') === 'true') {
      notify('Afspraak succesvol gewijzigd.')
      // Clean up URL
      window.history.replaceState({}, '', window.location.pathname)
    }
  } catch (err) {
    console.error('Error fetching appointments:', err)
  }
})


function openCancelModal(appointment: any) {
  appointmentToCancel.value = appointment;
  showConfirm.value = true;
}

  const referralsResponse = await http.get<Referral[]>('/referral/own');
  const referrals = referralsResponse.data;
  localStorage.setItem('referrals', JSON.stringify(referrals));

  const treatmentsResponse = await http.get<Treatment[]>('/treatment/all');
  const treatments = treatmentsResponse.data;
  localStorage.setItem('treatments', JSON.stringify(treatments));

  const specialismsResponse = await http.get<Specialism[]>('/specialism/all');
  const specialisms = specialismsResponse.data;
  localStorage.setItem('specialisms', JSON.stringify(specialisms));

  const appointmentsResponse = await http.get<Appointment[]>(`/appointment/filter-by/patient/${user.id}`);
  const appointments = appointmentsResponse.data;
  localStorage.setItem('appointments', JSON.stringify(appointments));
})

const {
  appointments,
  showConfirm,
  isCancelling,
  showToast,
  toastMessage,
  openCancelModal,
  closeCancelModal,
  confirmCancel,
  formatDate,
  formatTimeRange,
  getSpecialistName,
  getTreatmentDescription
} = usePatient()
</script>
