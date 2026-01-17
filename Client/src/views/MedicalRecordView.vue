<template>
  <div class="min-h-screen flex flex-col">
    <Header v-if="user.roles.includes('GP')" title="Huisarts" :roles="user.roles" />
    <Header v-if="user.roles.includes('SPEC')" title="Specialist" :roles="user.roles" />
    <Header v-else-if="user.roles.includes('PAT')" title="Patiënt" :roles="user.roles" />

    <div class="flex-1 flex justify-center px-4 py-8">
      <div class="w-full max-w-5xl space-y-6">

        <h2 class="text-2xl font-semibold text-center">
          Medische dossiërs
        </h2>

        <!-- Loading -->
        <div v-if="loading" class="text-center text-gray-500">
          Medische dossiërs laden…
        </div>

        <!-- Empty -->
        <div v-else-if="medicalRecords.length === 0" class="text-center text-gray-500">
          Geen medische dossiërs gevonden.
        </div>

        <!-- Records -->
        <div v-else class="space-y-4">
          <div v-for="record in medicalRecords"
               :key="record.id"
               class="p-6 bg-white shadow rounded space-y-3">
            <div class="flex justify-between items-center">
              <h3 class="text-lg font-semibold">
                Dossiër #{{ record.id }}
              </h3>
              <span class="text-sm text-gray-500">
                {{ formatDate(record.createdAt) }}
              </span>
            </div>

            <div class="text-sm text-gray-700">
              <p><strong>Patiënt naam:</strong> {{ patients[record.patientId] }}</p>
              <p><strong>Medewerker naam:</strong> {{ employees[record.employeeId] }}</p>
            </div>

            <div v-if="record.description">
              <p class="font-medium">Omschrijving</p>
              <p class="text-gray-700">{{ record.description }}</p>
            </div>

            <div v-if="record.diagnoses">
              <p class="font-medium">Diagnoses</p>
              <p class="text-gray-700">{{ record.diagnoses }}</p>
            </div>

            <div v-if="record.medicalReports">
              <p class="font-medium">Medisch verslag</p>
              <p class="text-gray-700">{{ record.medicalReports }}</p>
            </div>
          </div>
        </div>

      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  import Header from '@/components/Header.vue'
  import { useMedicalRecords } from '@/components/composeables/UseMedicalRecords'

  const user = JSON.parse(localStorage.getItem("user") ?? "[]")

  const {
    medicalRecords,
    loading,
    error,
    formatDate,
    patients,
    employees
  } = useMedicalRecords()
</script>

