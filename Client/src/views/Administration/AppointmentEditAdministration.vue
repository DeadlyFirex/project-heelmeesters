<template>
  <Header title="Administration" />

  <main class="flex flex-col items-center w-full p-6">
    <h2 class="text-3xl font-bold mb-6 text-center text-gray-800">Edit Appointment (Admin)</h2>

    <div v-if="!existingAppointment" class="flex flex-col items-center justify-center w-full p-6">
      <p class="text-gray-500">Loading appointment...</p>
    </div>

    <div v-else>
      <AppointmentHeader
        v-if="editStep === 1"
        :patientName="patientName"
        :specialistName="specialistName"
        :startTime="existingAppointment.startTime"
        :endTime="existingAppointment.endTime"
      />

      <WeekSelector
        v-if="editStep === 1"
        :selectedMonth="selectedMonth"
        :selectedYear="selectedYear"
        :canGoPrevWeek="canGoPrevWeek"
        :canGoNextWeek="canGoNextWeek"
        @prevWeek="prevWeek"
        @nextWeek="nextWeek"
      />

      <DaySlotsGrid
        v-if="editStep === 1"
        :weekDates="weekDates"
        :appointmentDuration="appointmentDuration"
        :getScheduleForDate="getScheduleForDate"
        :minDate="now"
        :maxDate="maxDate"
        @slotSelected="handleSlotSelect"
      />

      <AppointmentConfirmation
        v-if="editStep === 2"
        :existingAppointment="existingAppointment"
        :appointment="appointment"
        :patientName="patientName"
        :specialistName="specialistName"
        @submitUpdate="submitUpdate"
      />
    </div>
  </main>
</template>

<script setup lang="ts">
import Header from '@/components/Header.vue'
import AppointmentHeader from '@/components/Administration/AppointmentHeader.vue'
import WeekSelector from '@/components/Administration/WeekSelector.vue'
import DaySlotsGrid from '@/components/Administration/DaySlotGrid.vue'
import AppointmentConfirmation from '@/components/Administration/AppointmentConfirmation.vue'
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
