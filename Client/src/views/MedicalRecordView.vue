<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">

    <Header v-if="user.roles.includes('GP')" title="Huisarts" :roles="user.roles" />
    <Header v-if="user.roles.includes('SPEC')" title="Specialist" :roles="user.roles" />
    <Header v-else-if="user.roles.includes('PAT')" title="Patiënt" :roles="user.roles" />

    <div class="flex-1 flex justify-center px-4 py-8">
      <div class="w-full max-w-5xl space-y-8">

        <h2 class="text-3xl font-extrabold text-gray-900 text-center">
          Medische dossiers
        </h2>

        <div v-if="loading" class="text-center text-gray-500">
          Medische dossiers laden…
        </div>

        <div v-else-if="medicalRecords.length === 0" class="text-center text-gray-500">
          Geen medische dossiers gevonden.
        </div>

        <div v-else class="space-y-6 pt-8">
          <div v-for="record in medicalRecords"
               :key="record.id"
               class="bg-white rounded-xl shadow-md overflow-hidden border border-gray-200 hover:shadow-lg transition-shadow duration-200">
            <div class="bg-gray-100 px-6 py-4 flex justify-between items-center">
              <div>
                <h3 class="text-xl font-semibold text-gray-900">
                  {{ patients[record.patientId] ?? 'Onbekend patiënt' }}
                </h3>
                <p class="text-sm text-gray-600">
                  Behandelaar: {{ employees[record.employeeId] ?? 'Onbekend medewerker' }}
                </p>
              </div>
              <span class="text-sm text-gray-500">
                {{ formatDate(record.createdAt) }}
              </span>
            </div>

            <div class="bg-white border-t border-gray-200">
              <div v-if="record.description" class="py-4 px-6 border-b border-gray-300">
                <p class="text-gray-800 font-bold text-lg mb-2">Omschrijving:</p>
                <p class="text-gray-700 leading-relaxed">{{ record.description }}</p>
              </div>

              <div v-if="record.diagnoses" class="py-4 px-6 border-b border-gray-300">
                <p class="text-gray-800 font-bold text-lg mb-2">Diagnoses:</p>
                <p class="text-gray-700 leading-relaxed">{{ record.diagnoses }}</p>
              </div>

              <div v-if="record.medicalReports" class="py-4 px-6">
                <p class="text-gray-800 font-bold text-lg mb-2">Medisch verslag:</p>
                <p class="text-gray-700 leading-relaxed">{{ record.medicalReports }}</p>
              </div>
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

  const user = JSON.parse(localStorage.getItem("user") ?? "{}")

  const {
    medicalRecords,
    loading,
    error,
    formatDate,
    patients,
    employees
  } = useMedicalRecords()
</script>
