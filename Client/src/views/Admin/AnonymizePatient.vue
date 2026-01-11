<template>
  <Header
    title="Patiënten"
    :roles="currentUser.roles.map((r: number) => roleById[r]?.Code ?? r.toString())"
  />

  <div class="w-full flex justify-center">
    <div class="max-w-5xl w-full px-4 py-6 space-y-6">

      <h2 class="text-2xl font-bold">Patiënten</h2>

      <!-- Filters -->
      <div class="flex gap-4 mb-4">
        <input v-model="filterId" type="number" placeholder="ID filter" class="border p-2 rounded"/>
        <input v-model="filterName" type="text" placeholder="Naam filter" class="border p-2 rounded"/>
        <input v-model="filterEmail" type="text" placeholder="Email filter" class="border p-2 rounded"/>
      </div>

      <!-- Tabel Component -->
      <PatientTable
        :patients="paginatedPatients"
        :formatDate="formatDate"
        @sort="sortBy"
        @anonymize="anonymizePatient"
      />

      <!-- Pagination -->
      <div class="flex justify-center mt-4 gap-2">
        <button @click="goToPage(currentPage - 1)" :disabled="currentPage === 1" class="px-3 py-1 border rounded">Vorige</button>
        <span>Pagina {{ currentPage }} van {{ totalPages }}</span>
        <button @click="goToPage(currentPage + 1)" :disabled="currentPage === totalPages" class="px-3 py-1 border rounded">Volgende</button>
      </div>

    </div>
  </div>
</template>

<script setup lang="ts">
import Header from '@/components/Header.vue'
import PatientTable from '@/components/PatientTabel.vue'
import { ref } from 'vue'
import { usePatients } from '@/components/composeables/AnonymizePatients'

const roleById: Record<number, { Code: string }> = {}
const currentUser = ref(JSON.parse(localStorage.getItem('user') ?? '{}'))

const {
  filterId,
  filterName,
  filterEmail,
  sortKey,
  sortAsc,
  currentPage,
  totalPages,
  paginatedPatients,
  sortBy,
  goToPage,
  formatDate,
  anonymizePatient
} = usePatients()
</script>
