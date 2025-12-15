<script lang="ts" setup>
import { ref, onMounted, computed } from 'vue'

import FullCalendar from '@fullcalendar/vue3'
import timeGridPlugin from '@fullcalendar/timegrid'
import interactionPlugin from '@fullcalendar/interaction'
import { type EventInput, type EventClickArg } from '@fullcalendar/core'

import EventToast from '@/components/Toasts/EventToast.vue'
import Header from '@/components/Header.vue'
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue'

import http from '@/services/http'

import { type Event } from '@/types/event'
import { type Employee } from '@/types/employee'
import { type Referral } from '@/types/referral'
import { type Treatment } from '@/types/treatment'
import { type Specialism } from '@/types/specialism'
import { type Appointment } from '@/types/appointment'


const selectedEvent = ref<Event | null>(null)

const calendarOptions = ref({
  plugins: [timeGridPlugin, interactionPlugin],
  initialView: 'timeGridWeek',
  locale: 'nl',
  firstDay: 1,
  events: [] as EventInput[],
  height: 400,
  contentHeight: 'auto',
  titleFormat: {year: 'numeric', month: 'long'} as any,
  buttonText: { today: 'Vandaag', month: 'maand', week: 'week', day: 'dag', list: 'lijst'},
  allDaySlot: false,
  slotMinTime: "08:00:00",
  slotMaxTime: "20:00:00",
  nowIndicator: true,
  eventClick: function(info: EventClickArg){
    selectedEvent.value = {
      title: info.event.title,
      start: info.event.start ?? undefined,
      end: info.event.end ?? undefined,
      treatment: info.event.extendedProps.treatment,
      specialism: info.event.extendedProps.specialism
    }
  }
})

const hasEvents = computed(() => (calendarOptions.value.events as EventInput[]).length > 0)

onMounted(async () => {
  const employeesResponse = await http.get<Employee[]>('/employee/all');
  const employees = employeesResponse.data;
  localStorage.setItem('employees', JSON.stringify(employees));
  const employeeMap = new Map<number, Employee>()
  employees.forEach(e => employeeMap.set(e.id, e))

  const referralsResponse = await http.get<Referral[]>('/referral/own');
  const referrals = referralsResponse.data;
  localStorage.setItem('referrals', JSON.stringify(referrals));
  const referralMap = new Map<number, Referral>()
  referrals.forEach(t => referralMap.set(t.id, t))

  const treatmentsResponse = await http.get<Treatment[]>('/treatment/all');
  const treatments = treatmentsResponse.data;
  localStorage.setItem('treatments', JSON.stringify(treatments));
  const treatmentMap = new Map<number, Treatment>()
  treatments.forEach(t => treatmentMap.set(t.id, t))

  const specialismsResponse = await http.get<Specialism[]>('/specialism/all');
  const specialisms = specialismsResponse.data;
  localStorage.setItem('specialisms', JSON.stringify(specialisms));
  const specialismMap = new Map<number, Specialism>()
  specialisms.forEach(s => specialismMap.set(s.id, s))

  const user = localStorage.getItem('user')!;
  const appointments = await http.get<Appointment[]>(`/appointment/filter-by/patient/${JSON.parse(user).id}`);
  const eventsJSON = await appointments.data

  const events: EventInput[] = eventsJSON.map((appointment: Appointment) => {
    const employee = employeeMap.get(appointment.specialistId)
    const referral = referralMap.get(appointment.referralId)
    const treatment = referral ? treatmentMap.get(referral?.treatmentId) : undefined
    const specialism = referral ? specialismMap.get(referral?.specialismId) : undefined

    return{
    title: employee ? `${employee.firstName} ${employee.lastName}` : undefined ,
    start: appointment.startTime,
    end: appointment.endTime,
    extendedProps: {
      treatment: treatment?.description,
      specialism: specialism?.name
    }
  }
  })

  calendarOptions.value.events = events
})
</script>

<template>
  <Header title="Patiënt" class="h-24">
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

  <main class="w-screen flex flex-col items-center p-6">
    <div class="w-full max-w-5xl relative">
      <FullCalendar :options="calendarOptions" />

      <EventToast
        v-if="selectedEvent"
        class="absolute top-1/2 left-1/2 -translate-x-1/2 -translate-y-1/2"
        :title="selectedEvent.title"
        :start="selectedEvent.start"
        :end="selectedEvent.end"
        :treatment="selectedEvent.treatment"
        :specialism="selectedEvent.specialism"
        @close="selectedEvent = null"
      />
    </div>

    <div
      v-if="!hasEvents"
      class="mt-4 text-center text-gray-500 font-semibold text-lg w-full max-w-5xl">
        Geen afspraken beschikbaar
    </div>
  </main>
</template>

<style>
@import "../assets/agenda.css";
</style>