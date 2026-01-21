<template>
  <div class="w-full max-w-lg flex flex-col gap-6 bg-red-50 rounded-xl p-6 shadow-md">
    <h3 class="text-2xl font-bold text-gray-800">Bevestig Update</h3>

    <p><strong>Patient:</strong> {{ patientName }}</p>
    <p><strong>Specialist:</strong> {{ specialistName }}</p>

    <div>
      <p><strong>Oude datum en tijd</strong></p>
      <p class="line-through text-gray-600">
        {{ new Date(existingAppointment.startTime).toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' }) }}
        om
        {{ new Date(existingAppointment.startTime).toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }} -
        {{ new Date(existingAppointment.endTime).toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
      </p>
    </div>

    <div>
      <p><strong>Nieuwe datum:</strong></p>
      <p class="text-green-700 font-semibold">
        {{ appointment.date ? appointment.date.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' }) : 'Not selected' }}
      </p>
    </div>

    <div>
      <p><strong>Nieuwe tijd:</strong></p>
      <p v-if="appointment.slot" class="text-green-700 font-semibold">
        {{ appointment.slot.start.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }} -
        {{ appointment.slot.end.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
      </p>
      <p v-else>Niet geselecteerd</p>
    </div>

    <button
      class="w-full py-4 text-lg bg-green-600 hover:bg-green-500 text-white font-extrabold rounded-xl transition-colors"
      @click="$emit('submitUpdate')"
    >
      Bevestig update
    </button>
  </div>
</template>

<script setup lang="ts">
const props = defineProps<{
  existingAppointment: any
  appointment: any
  patientName: string
  specialistName: string
}>()
</script>
