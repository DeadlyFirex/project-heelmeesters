<template>
  <div v-if="appointments.length > 0" class="w-full max-w-2xl space-y-4">
    <div
      v-for="appointment in appointments"
      :key="appointment.id"
      class="bg-white rounded-xl shadow-md p-5 border border-gray-200 hover:shadow-lg transition mx-auto"
      :data-id="appointment.id"
    >
      <div class="text-center text-gray-700 font-semibold mb-3 text-lg">
        {{ formatDateTime(appointment.startTime, appointment.endTime) }}
      </div>
      <div class="space-y-1 text-gray-800 text-center">
        <div><span class="font-medium">Patient:</span> {{ getPatientName(appointment.patientId) }}</div>
        <div><span class="font-medium">Specialist:</span> {{ getEmployeeName(appointment.specialistId) }}</div>
        <div v-if="appointment.remark"><span class="font-medium">Remark:</span> {{ appointment.remark }}</div>
        <div v-if="appointment.result"><span class="font-medium">Result:</span> {{ appointment.result }}</div>
      </div>
      <div class="flex justify-center gap-4 mt-3">
        <button
          @click="$emit('edit', appointment.id!)"
          class="px-3 py-1 bg-yellow-400 text-white rounded-lg hover:bg-yellow-500 transition"
        >
          Edit
        </button>
        <button
          @click="$emit('delete', appointment.id!)"
          class="px-3 py-1 bg-red-500 text-white rounded-lg hover:bg-red-600 transition"
        >
          Cancel
        </button>
      </div>
    </div>
    <p v-if="appointments.length === 0" class="text-gray-500 text-center mt-4">No upcoming appointments.</p>
  </div>
</template>

<script setup lang="ts">
interface Appointment {
  id: number
  patientId: number
  specialistId: number
  startTime: string
  endTime: string
  remark?: string | null
  result?: string | null
}

const props = defineProps<{
  appointments: Appointment[]
  getPatientName: (id?: number) => string
  getEmployeeName: (id?: number) => string
  formatDateTime?: (start: string, end: string) => string
}>()

const emit = defineEmits<{
  (e: 'edit', id: number): void
  (e: 'delete', id: number): void
}>()

const formatDateTime = props.formatDateTime ?? ((start: string, end: string) => `${start} - ${end}`)
</script>
