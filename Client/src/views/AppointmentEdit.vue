﻿<script lang="ts" setup>
import Button from '@/components/Buttons/Button.vue';
import DaySlot from '@/components/DaySlot.vue';
import Header from '@/components/Header.vue';
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue';
import router from '@/router';
import { onMounted, ref, computed } from 'vue';
import http from '@/services/http';
import { useRoute } from 'vue-router';

const route = useRoute();
const appointmentId = Number(route.params.id);

const userJson = localStorage.getItem('user');
const user = userJson ? JSON.parse(userJson) : {};

const existingAppointment = ref<any>(null);
const specialistSchedule = ref<{ start: Date, end: Date }[]>([]);
const appointmentDuration = ref<number | null>(null);
const editStep = ref(1); // 1 = agenda view, 2 = confirmation view

const appointment = ref<{
  referral?: { id: number, value: string }
  specialist?: { id: number, value: string }
  date?: Date
  slot?: { start: Date, end: Date }
}>({});

const currentDate = new Date();
const currentYear = currentDate.getFullYear();

// Date constraints for DaySlot
const now = new Date();
const maxDateConstraint = new Date();
maxDateConstraint.setFullYear(currentYear + 2);

function getDateWeek() {
  const currentDate = new Date();
  const januaryFirst = new Date(currentDate.getFullYear(), 0, 1);
  const daysToNextMonday =
    (januaryFirst.getDay() === 1) ? 0 : (7 - januaryFirst.getDay()) % 7;
  const nextMonday =
    new Date(currentDate.getFullYear(), 0, januaryFirst.getDate() + daysToNextMonday);

  const currentTime = currentDate.getTime();
  const nextMondayTime = nextMonday.getTime();

  return (currentTime < nextMondayTime) ? 52 :
    (currentTime > nextMondayTime ?
      Math.ceil((currentTime - nextMondayTime) / (24 * 3600 * 1000 * 7)) : 1);
}

function getDatesOfWeek(week: number, year: number) {
  const simple = new Date(year, 0, 1 + (week - 1) * 7);
  const dow = simple.getDay();
  const isoMonday = new Date(simple);
  isoMonday.setDate(simple.getDate() - ((dow + 6) % 7));

  const days: Date[] = [];
  for (let i = 0; i < 7; i++) {
    const day = new Date(isoMonday);
    day.setDate(isoMonday.getDate() + i);
    days.push(day);
  }

  return days;
}

const initialWeek = getDateWeek();
const selectedWeek = ref<number>(initialWeek);
const selectedYear = ref<number>(currentYear);

const minWeek = initialWeek;
const minYear = currentYear;

const maxYear = currentYear + 2;
const maxWeek = 52;

const weekDates = computed(() => getDatesOfWeek(selectedWeek.value, selectedYear.value));

const canGoPrevWeek = computed(() => {
  if (selectedYear.value < minYear) return false;
  return !(selectedYear.value === minYear && selectedWeek.value <= minWeek);
});

const canGoNextWeek = computed(() => {
  if (selectedYear.value > maxYear) return false;
  return !(selectedYear.value === maxYear && selectedWeek.value >= maxWeek);
});

const monthNames = ['januari', 'februari', 'maart', 'april', 'mei', 'juni', 'juli', 'augustus', 'september', 'oktober', 'november', 'december'];
const selectedMonth = computed(() => {
  const mon = weekDates.value[0];
  return mon ? monthNames[mon.getMonth()] : '';
});

function nextWeek() {
  if (!canGoNextWeek.value) return;

  if (selectedWeek.value === 52) {
    selectedWeek.value = 1;
    selectedYear.value++;
  } else {
    selectedWeek.value++;
  }
}

function prevWeek() {
  if (!canGoPrevWeek.value) return;

  if (selectedWeek.value === 1) {
    selectedWeek.value = 52;
    selectedYear.value--;
  } else {
    selectedWeek.value--;
  }
}

async function loadAppointment() {
  try {
    const res = await http.get<any[]>('/appointment/own');
    const appointments = res.data;
    existingAppointment.value = appointments.find((a: any) => a.id === appointmentId);

    if (!existingAppointment.value) {
      alert('Afspraak niet gevonden');
      router.push('/patient/dashboard');
      return;
    }

    // Pre-fill appointment data
    appointment.value.referral = {
      id: existingAppointment.value.referralId,
      value: existingAppointment.value.referral?.treatment?.description || ''
    };

    appointment.value.specialist = {
      id: existingAppointment.value.specialistId,
      value: `${existingAppointment.value.specialist?.firstName || ''} ${existingAppointment.value.specialist?.lastName || ''}`.trim()
    };

    // Load duration from treatment
    const treatmentId = existingAppointment.value.referral?.treatment?.id;
    if (treatmentId) {
      await getDuration(treatmentId);
    }

    // Load specialist schedule
    await getSchedule(existingAppointment.value.specialistId);

  } catch (e) {
    console.error(e);
    alert('Fout bij het ophalen van de afspraak');
    router.push('/patient/dashboard');
  }
}

async function getDuration(treatmentId: number) {
  try {
    const res = await http.get<any>(`/treatment/${treatmentId}`);
    appointmentDuration.value = res.data.duration;
  } catch (e) {
    console.error(e);
  }
}

async function getSchedule(specialistId: number) {
  try {
    const res = await http.get<any[]>(`/appointment/filter-by/specialist/${specialistId}`);

    // Include ALL appointments (including the current one being edited)
    // This ensures the current time slot remains blocked and cannot be selected
    specialistSchedule.value = res.data.map((appointment: any) => ({
      start: appointment.startTime,
      end: appointment.endTime,
      description: appointment.remark || 'Afspraak'
    }));
  } catch (e) {
    console.error(e);
  }
}

function getScheduleForDate(date: Date) {
  return specialistSchedule.value.filter(event => {
    const start = new Date(event.start);
    return start.getFullYear() === date.getFullYear() &&
      start.getMonth() === date.getMonth() &&
      start.getDate() === date.getDate();
  });
}

function handleSlotSelect(slot: { date: Date; start: Date; end: Date }) {
  appointment.value.date = slot.date;
  appointment.value.slot = { start: slot.start, end: slot.end };
  editStep.value = 2; // Move to confirmation view
}

async function submitUpdate() {
  if (!appointment.value.slot) {
    alert('Selecteer een nieuwe datum en tijd voor de afspraak');
    return;
  }

  const start = new Date(appointment.value.slot.start.getTime() + (60 * 60 * 1000));

  const dto = {
    StartTime: start,
    Remark: existingAppointment.value?.remark || ''
  };

  try {
    const res = await http.put<any>(`/appointment/${appointmentId}`, dto);

    if (res.status !== 200) {
      const err = res.data;
      alert('Fout bij het wijzigen van de afspraak: ' + (err.error || 'Onbekende fout'));
      return;
    }

    // Success - navigate back to dashboard
    router.push('/patient/dashboard?updated=true');
  } catch (e: any) {
    console.error(e);
    const errMsg = e.response?.data?.error || 'Er is iets misgegaan bij het wijzigen van de afspraak';
    alert(errMsg);
  }
}

onMounted(async () => {
  await loadAppointment();
});
</script>

<template>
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

    <!-- Step 1: Agenda View -->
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
        <div class="grid grid-cols-7 gap-3">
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

    <!-- Step 2: Confirmation View -->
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

