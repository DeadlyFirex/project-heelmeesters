<script lang="ts" setup>
import { ref, onMounted, computed } from 'vue'
import FullCalendar from '@fullcalendar/vue3'
import { type EventInput } from '@fullcalendar/core'
import timeGridPlugin from '@fullcalendar/timegrid'
import interactionPlugin from '@fullcalendar/interaction'
import type { EventClickArg } from '@fullcalendar/core'
import EventToast from '@/components/Toasts/EventToast.vue'
import Header from '@/components/Header.vue'
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue'
import axios from 'axios'
interface Ievent {
  title: string
  start: Date | undefined
  end: Date | undefined
  description?: string | undefined
}

const API_BASE_URL = 'http://localhost:8080'

const selectedEvent = ref<Ievent | null>(null)

const token = JSON.parse(localStorage.getItem('user') ?? '').token
const headers = {Authorization: `Bearer ${token}`,}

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
          description: info.event.extendedProps.description
    }
  }
})

const hasEvents = computed(() => (calendarOptions.value.events as EventInput[]).length > 0)

onMounted(async () => {
  const specialistsResponse = await axios.get(`${API_BASE_URL}/employee/all`, {headers});
  const specialists = specialistsResponse.data;
  localStorage.setItem('specialists', JSON.stringify(specialists));

  const user = localStorage.getItem('user')!;
  const appointments = await axios.get(`${API_BASE_URL}/appointment/filter-by/patient/${JSON.parse(user).id}`, {headers});
  const eventsJSON = await appointments.data

  const events: EventInput[] = eventsJSON.map((appointment: any) => ({
    title: `Afspraak met specialist #${appointment.specialistId}`,
    start: appointment.startTime,
    end: appointment.endTime,
    extendedProps: {
      remark: appointment.remark,
      result: appointment.result,
      referralId: appointment.referralId
    }
}))

console.log(events)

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
        :description="selectedEvent.description"
        @close="selectedEvent = null"
      />
    </div>

    <div
      v-if="!hasEvents"
      class="mt-4 text-center text-gray-500 font-semibold text-lg w-full max-w-5xl"
    >
      Geen afspraken beschikbaar
    </div>
  </main>
</template>

<style>
.fc {
  font-family: 'Inter', sans-serif;
  color: #111;
}

.fc-toolbar-title {
  font-size: 1.5rem;
  font-weight: 600;
  color: #111;
}

.fc-button {
  background: #8B0000 !important;
  border: 1px solid #4a0000 !important;
  color: white !important;
  padding: 4px 10px !important;
  border-radius: 6px !important;
  transition: 150ms ease;
}

.fc-button:hover {
  filter: brightness(1.1);
}

.fc-button.fc-button-active {
  background: #a40000 !important;
}

.fc-day-today {
  background: #fff5f5 !important;
}

.fc-timegrid-slot {
  border-color: #ddd !important;
}

.fc-timegrid-slot-label {
  color: #444;
  font-weight: 500;
}

.fc-event {
  background: #8B0000 !important;
  border: 1px solid #4a0000 !important;
  color: white !important;
  padding: 4px 6px !important;
  border-radius: 6px !important;
  transition: 150ms ease;
}

.fc-event:hover {
  filter: brightness(1.1);
}

.fc-event-title {
  font-weight: 600 !important;
}

.fc-event-time {
  opacity: 0.9 !important;
}

.fc-scrollgrid, .fc-scrollgrid-section > td {
  border-color: #ddd !important;
}

.fc-col-header-cell {
  background: #fafafa !important;
  border-color: #ddd !important;
}

.fc-col-header-cell-cushion {
  color: #111 !important;
  font-weight: 600;
}
</style>