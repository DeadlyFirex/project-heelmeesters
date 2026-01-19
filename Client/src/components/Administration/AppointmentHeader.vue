<template>
  <div class="bg-red-50 rounded-lg p-4 mb-6 shadow-sm w-full max-w-6xl">
    <p><strong>Patient:</strong> {{ patientName }}</p>
    <p><strong>Specialist:</strong> {{ specialistName }}</p>
    <p>
      <strong>Current time:</strong>
      {{ new Date(startTime).toLocaleDateString('nl-NL') }}
      {{ new Date(startTime).toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
      -
      {{ new Date(endTime).toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
    </p>
  </div>
</template>

<script setup lang="ts">
const props = defineProps<{
  patientName: string
  specialistName: string
  startTime: string | Date
  endTime: string | Date
}>()
</script>
