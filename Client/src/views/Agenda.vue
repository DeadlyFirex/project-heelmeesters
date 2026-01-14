<script lang="ts" setup>
  import FullCalendar from '@fullcalendar/vue3'

  import EventToast from '@/components/Toasts/EventToast.vue'
  import Header from '@/components/Header.vue'

  import { useAgenda } from '@/components/composeables/UseAgenda';

  const {calendarOptions, selectedEvent, hasEvents, user} = useAgenda();
</script>

<template>
  <Header v-if="user.roles?.includes('PAT')" title="Patiënt" :roles="user.roles"></Header>
  <Header v-else-if="user.roles?.includes('SPEC')" title="Specialist" :roles="user.roles"></Header>


  <main class="w-screen flex flex-col items-center p-6">
    <div class="w-full max-w-5xl relative" id="agenda">
      <div
        id="error-message-no-appointments"
        v-if="!hasEvents"
        class="mt-4 text-center text-gray-500 font-semibold text-lg w-full max-w-5xl">
          Geen afspraken beschikbaar
      </div>
      <FullCalendar :options="calendarOptions" />

      <EventToast
        id="selectedEvent"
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


  </main>
</template>

<style>
@import "../assets/agenda.css";
</style>
