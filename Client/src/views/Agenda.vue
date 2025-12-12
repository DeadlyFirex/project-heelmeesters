<script lang="ts" setup>
import { ref, onMounted } from 'vue'
import FullCalendar from '@fullcalendar/vue3'
import { Calendar, type EventInput } from '@fullcalendar/core'
import timeGridPlugin from '@fullcalendar/timegrid'
import interactionPlugin from '@fullcalendar/interaction'
import type { EventClickArg } from '@fullcalendar/core'
import EventToast from '@/components/Toasts/EventToast.vue'
import Header from '@/components/Header.vue'

interface Ievent {
  title: string
  start: Date | undefined
  end: Date | undefined
}

const selectedEvent = ref<Ievent | null>(null)

const calendarOptions = ref({
  plugins: [timeGridPlugin, interactionPlugin],
  initialView: 'timeGridWeek',
  locale: 'nl',
  firstDay: 1,
  events: [] as EventInput[],
  height: 400,
  contentHeight: 'auto',
  titleFormat: {
    year: 'numeric',
    month: 'long'
  } as any,
  buttonText: {
    today:    'Vandaag',
    month:    'maand',
    week:     'week',
    day:      'dag',
    list:     'lijst'
    },
  allDaySlot: false,
  slotMinTime: "08:00:00",
  slotMaxTime: "20:00:00",
  nowIndicator: true,
  eventClick: function(info: EventClickArg){
        selectedEvent.value = {
        title: info.event.title,
        start: info.event.start ?? undefined,
        end: info.event.end ?? undefined
    }
  }
})

onMounted(async () => {
  const res = await fetch('http://localhost:8080/appointment/patient/1')
  console.log(res)
  const eventsJSON = await res.json()

  const events: Ievent[] = eventsJSON.map((appointment: any) => {
    return {
      title: appointment.specialistName,
      start: appointment.start,
      end: appointment.end
    }
  })

  calendarOptions.value.events = events
})
</script>

<template>
  <Header title="Patiënt" class="h-24" />

  <main class="w-screen flex justify-center p-6">
    <div class="w-full max-w-5xl relative">
      <FullCalendar :options="calendarOptions" />

      <EventToast
        v-if="selectedEvent"
        class="absolute top-1/2 left-1/2 -translate-x-1/2 -translate-y-1/2"
        :title="selectedEvent.title"
        :start="selectedEvent.start"
        :end="selectedEvent.end"
        @close="selectedEvent = null"
      />
    </div>
  </main>
</template>