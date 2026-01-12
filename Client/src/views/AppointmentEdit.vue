<script lang="ts" setup>
import Button from '@/components/Buttons/Button.vue';
import DaySlot from '@/components/DaySlot.vue';
import Header from '@/components/Header.vue';
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue';
import router from '@/router';
import { useAppointmentEdit } from '../components/composeables/UseAppointmentEdit';


const userJson = localStorage.getItem('user');
const user = userJson ? JSON.parse(userJson) : {};

const {
  existingAppointment,
  appointment,
  editStep,
  selectedWeek,
  selectedYear,
  weekDates,
  selectedMonth,
  canGoPrevWeek,
  canGoNextWeek,
  now,
  maxDateConstraint,
  appointmentDuration,
  nextWeek,
  prevWeek,
  getScheduleForDate,
  handleSlotSelect,
  submitUpdate
} = useAppointmentEdit();
</script>

<template>
  <!-- Template blijft hetzelfde, maar vervang grid-cols-7 door grid-cols-5 -->
  <Header title="Patiënt" :roles="user.roles">
    <ButtonNavigation type="button" @click="$router.push('/patient/dashboard')">
      Dashboard
    </ButtonNavigation>

    <ButtonNavigation type="button" @click="$router.push('/patient/agenda')">
      Mijn agenda
    </ButtonNavigation>

    <ButtonNavigation type="button" @click="$router.push('/appointments/create')">
      Afspraak maken
    </ButtonNavigation>
  </Header>

  <main class="flex w-screen">
    <div v-if="!existingAppointment" class="flex flex-col items-center justify-center w-full p-6">
      <p class="text-gray-500">Afspraak laden...</p>
    </div>

    <div v-else-if="editStep === 1" class="flex flex-col items-center w-full p-6 gap-6">
      <Button
        @click="$router.push('/patient/dashboard')"
        class="absolute top-29 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm">
        Terug
      </Button>

      <div class="w-full max-w-6xl">
        <h2 class="text-2xl font-bold text-gray-800 mb-4">Afspraak wijzigen</h2>

        <div class="bg-red-50 rounded-lg p-4 mb-6 shadow-sm">
          <p class="text-sm text-gray-700 mb-2"><strong>Behandeling:</strong> {{ appointment.referral?.value }}</p>
          <p class="text-sm text-gray-700 mb-2"><strong>Specialist:</strong> {{ appointment.specialist?.value }}</p>
          <p class="text-sm text-gray-700"><strong>Huidige tijd:</strong>
            {{ new Date(existingAppointment.startTime).toLocaleDateString('nl-NL') }}
            {{ new Date(existingAppointment.startTime).toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
          </p>
        </div>

        <p class="text-lg font-semibold text-gray-700 mb-4">Selecteer een nieuwe datum en tijd:</p>
      </div>

      <div class="flex items-center gap-4 mb-4 bg-red-50 rounded-lg p-3 shadow-sm">
        <Button
          class="py-1 px-3 bg-[#8B0000] text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed"
          :disabled="!canGoPrevWeek"
          @click="prevWeek()">
          Vorige week
        </Button>

        <p class="text-red-900 font-semibold text-center">{{ selectedMonth }} / {{ selectedYear }}</p>

        <Button
          class="py-1 px-3 bg-[#8B0000] text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed"
          :disabled="!canGoNextWeek"
          @click="nextWeek()">
          Volgende week
        </Button>
      </div>

      <div class="bg-white p-6 rounded-lg shadow-inner max-h-[80vh] overflow-y-auto w-full max-w-6xl mx-auto">
        <div class="grid grid-cols-5 gap-3">
          <DaySlot
            v-for="day in weekDates"
            :key="day.toISOString()"
            :date="day"
            :minDate="now"
            :maxDate="maxDateConstraint"
            :schedule="getScheduleForDate(day)"
            :duration="appointmentDuration"
            @select="(slot) => { handleSlotSelect(slot) }"
          ></DaySlot>
        </div>
      </div>
    </div>

    <div v-else-if="editStep === 2" class="w-full flex flex-col items-center gap-4 p-6">
      <Button
        @click="editStep = 1"
        class="absolute top-29 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm">
        Terug
      </Button>

      <div class="w-full flex items-center justify-center h-full pt-34">
        <div class="w-full max-w-lg flex flex-col gap-6 bg-red-50 rounded-xl p-6 shadow-md">
          <h3 class="text-2xl font-bold text-gray-800">Bevestig wijziging</h3>

          <div>
            <p class="font-black text-xl">Behandeling</p>
            <p class="text-m">{{ appointment.referral?.value }}</p>
          </div>

          <div>
            <p class="font-black text-xl">Specialist</p>
            <p class="text-m">{{ appointment.specialist?.value }}</p>
          </div>

          <div>
            <p class="font-black text-xl">Oude datum en tijd</p>
            <p class="text-m text-gray-600 line-through">
              {{ new Date(existingAppointment.startTime).toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' }) }}
              om
              {{ new Date(existingAppointment.startTime).toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
            </p>
          </div>

          <div>
            <p class="font-black text-xl">Nieuwe datum</p>
            <p class="text-m text-green-700 font-semibold">
              {{ appointment.date ? appointment.date.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' }) : 'Nog niet gekozen' }}
            </p>
          </div>

          <div>
            <p class="font-black text-xl">Nieuwe tijd</p>
            <p v-if="appointment.slot" class="text-m text-green-700 font-semibold">
              {{ appointment.slot.start.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
              -
              {{ appointment.slot.end.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
            </p>
            <p v-else class="text-m">Nog niet gekozen</p>
          </div>

          <form @submit.prevent="submitUpdate" class="pt-4">
            <Button
              type="submit"
              class="w-full py-4 text-lg bg-green-600 hover:bg-green-500 text-white font-extrabold rounded-xl transition-colors">
              Bevestig wijziging
            </Button>
          </form>
        </div>
      </div>
    </div>
  </main>
</template>
