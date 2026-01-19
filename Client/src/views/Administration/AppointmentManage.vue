<template>
  <Header />
  <div class="min-h-screen flex flex-col items-center bg-gray-50 p-6">
    <h2 class="text-3xl font-bold mb-6 text-center text-gray-800">Upcoming Appointments (Admin)</h2>

    <AppointmentsFilters
      v-model:patientSearch="patientSearch"
      v-model:employeeSearch="employeeSearch"
    />

    <AppointmentsList
      :appointments="paginatedAppointments"
      :getPatientName="getPatientName"
      :getEmployeeName="getEmployeeName"
      :formatDateTime="formatDateTime"
      @edit="goToEdit"
      @delete="deleteAppointment"
    />

    <PaginationControls
      v-if="filteredAppointments.length > pageSize"
      :currentPage="currentPage"
      :totalPages="totalPages"
      @next="nextPage"
      @prev="prevPage"
    />
  </div>
</template>

<script setup lang="ts">
import Header from '@/components/Header.vue'
import AppointmentsFilters from '@/components/Administration/AppointmentsFilter.vue'
import AppointmentsList from '@/components/Administration/AppointmentsList.vue'
import PaginationControls from '@/components/Administration/PaginationControls.vue'

import { onMounted } from 'vue'

import { useAppointmentsAdministration } from '@/components/composeables/UseAppointmentAdministration'

const {
  patientSearch,
  employeeSearch,
  appointments,
  filteredAppointments,
  paginatedAppointments,
  getPatientName,
  getEmployeeName,
  fetchAppointments,
  fetchPatients,
  fetchEmployees,
  deleteAppointment,
  goToEdit,
  currentPage,
  pageSize,
  totalPages,
  nextPage,
  prevPage,
  formatDateTime
} = useAppointmentsAdministration()

onMounted(async () => {
  await Promise.all([fetchPatients(), fetchEmployees(), fetchAppointments()])
})
</script>
