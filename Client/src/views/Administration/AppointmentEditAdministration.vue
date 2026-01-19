<template>
  <Header title="Administration" />

  <main class="flex flex-col items-center w-full p-6">
    <h2 class="text-3xl font-bold mb-6 text-center text-gray-800">Edit Appointment (Admin)</h2>

    <div v-if="!existingAppointment" class="flex flex-col items-center justify-center w-full p-6">
      <p class="text-gray-500">Loading appointment...</p>
    </div>

    <div v-else-if="editStep === 1" class="flex flex-col items-center w-full p-6 gap-6">
      <div class="w-full max-w-6xl">
        <h3 class="text-2xl font-bold text-gray-800 mb-4">Edit Appointment</h3>

        <div class="bg-red-50 rounded-lg p-4 mb-6 shadow-sm">
          <p><strong>Patient:</strong> {{ patientName }}</p>
          <p><strong>Specialist:</strong> {{ specialistName }}</p>
          <p>
            <strong>Current time:</strong>
            {{ new Date(existingAppointment.startTime).toLocaleDateString('nl-NL') }}
            {{ new Date(existingAppointment.startTime).toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
          </p>
        </div>

        <p class="text-lg font-semibold text-gray-700 mb-4">Select a new date and time:</p>
      </div>

      <div class="flex items-center gap-4 mb-4 bg-red-50 rounded-lg p-3 shadow-sm">
        <button
          class="py-1 px-3 bg-red-700 text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed"
          :disabled="!canGoPrevWeek"
          @click="prevWeek()"
        >
          Previous week
        </button>

        <p class="text-red-900 font-semibold text-center">{{ selectedMonth }} / {{ selectedYear }}</p>

        <button
          class="py-1 px-3 bg-red-700 text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed"
          :disabled="!canGoNextWeek"
          @click="nextWeek()"
        >
          Next week
        </button>
      </div>

      <div class="bg-white p-6 rounded-lg shadow-inner max-h-[80vh] overflow-y-auto w-full max-w-6xl mx-auto">
        <div class="grid grid-cols-5 gap-3">
          <DaySlot
            v-for="day in weekDates"
            :key="day.toISOString()"
            :date="day"
            :minDate="now"
            :maxDate="maxDate"
            :schedule="getScheduleForDate(day)"
            :duration="appointmentDuration"
            @select="handleSlotSelect"
          />
        </div>
      </div>
    </div>

    <div v-else-if="editStep === 2" class="w-full flex flex-col items-center gap-4 p-6">
      <div class="w-full max-w-lg flex flex-col gap-6 bg-red-50 rounded-xl p-6 shadow-md">
        <h3 class="text-2xl font-bold text-gray-800">Confirm Update</h3>

        <p><strong>Patient:</strong> {{ patientName }}</p>
        <p><strong>Specialist:</strong> {{ specialistName }}</p>

        <div>
          <p><strong>Old date/time:</strong></p>
          <p class="line-through text-gray-600">
            {{ new Date(existingAppointment.startTime).toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' }) }}
            at
            {{ new Date(existingAppointment.startTime).toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }} -
            {{ new Date(existingAppointment.endTime).toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}

          </p>
        </div>

        <div>
          <p><strong>New date:</strong></p>
          <p class="text-green-700 font-semibold">
            {{ appointment.date ? appointment.date.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' }) : 'Not selected' }}
          </p>
        </div>

        <div>
          <p><strong>New time:</strong></p>
          <p v-if="appointment.slot" class="text-green-700 font-semibold">
            {{ appointment.slot.start.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }} -
            {{ appointment.slot.end.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' }) }}
          </p>
          <p v-else>Not selected</p>
        </div>

        <button
          class="w-full py-4 text-lg bg-green-600 hover:bg-green-500 text-white font-extrabold rounded-xl transition-colors"
          @click="submitUpdate"
        >
          Confirm Update
        </button>
      </div>
    </div>
  </main>
</template>

<script setup lang="ts">
import Header from '@/components/Header.vue'
import DaySlot from '@/components/DaySlot.vue'
import { UseAppointmentEditAdministration } from '@/components/composeables/UseAppointmentEditAdministration'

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
  maxDate,
  appointmentDuration,
  nextWeek,
  prevWeek,
  getScheduleForDate,
  handleSlotSelect,
  submitUpdate,
  patientName,
  specialistName
} = UseAppointmentEditAdministration()
</script>
