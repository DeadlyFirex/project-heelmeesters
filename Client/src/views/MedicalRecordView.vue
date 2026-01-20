<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header v-if="user.roles.includes('GP')" title="Huisarts" :roles="user.roles" />
    <Header v-if="user.roles.includes('SPEC')" title="Specialist" :roles="user.roles" />
    <Header v-else-if="user.roles.includes('PAT')" title="Patiënt" :roles="user.roles" />

    <div class="flex-1 flex justify-center px-4 py-8">
      <div class="w-full max-w-5xl space-y-8">

        <div class="flex justify-start">
          <button v-if="user.roles.includes('PAT')"
                  @click="$router.push('/patient/dashboard')"
                  class="px-4 py-2 text-sm font-semibold bg-red-800 text-white rounded-full hover:bg-red-700 transition-colors">
            Terug naar dashboard
          </button>

          <button v-else-if="user.roles.includes('GP') || user.roles.includes('SPEC')"
                  @click="$router.push('/patients')"
                  class="px-4 py-2 text-sm font-semibold bg-red-800 text-white rounded-full hover:bg-red-700 transition-colors">
            Terug naar patiënten
          </button>
        </div>

        <h2 v-if="hasAccess && medicalRecords.length > 0"
            class="text-3xl font-extrabold text-gray-900 text-center pb-10">
          Medisch dossier van {{ patients[patientId ?? user.id] }}
        </h2>

        <template v-if="loading">
          <div class="text-center text-gray-500">Medisch dossier laadt…</div>
        </template>

        <template v-else-if="!hasAccess">
          <div class="bg-red-50 border border-red-200 text-red-700 p-6 rounded-xl">
            U heeft geen toegang tot deze gegevens.
          </div>
        </template>

        <template v-else-if="medicalRecords.length === 0">
          <div class="text-center text-gray-500">Geen medisch dossier gevonden.</div>
        </template>

        <template v-else>
          <div class="flex justify-end mb-4 items-center gap-3">
            <label for="monthFilter" class="font-medium text-gray-700 whitespace-nowrap">Filter op maand:</label>
            <select id="monthFilter" v-model="selectedMonth" class="px-3 py-2 border rounded-lg shadow-sm focus:ring-2 focus:ring-red-900 focus:outline-none">
              <option value="">Alle maanden</option>
              <option v-for="month in availableMonths" :key="month.value" :value="month.value">
                {{ month.label }}
              </option>
            </select>
          </div>

          <div class="space-y-6 pt-4">
            <div v-for="record in filteredRecords"
                 :key="record.id"
                 class="bg-white rounded-xl shadow-md overflow-hidden border border-gray-200 hover:shadow-lg transition-shadow duration-200">

              <div class="bg-gray-100 px-6 py-4 flex justify-between items-center cursor-pointer"
                   @click="toggle(record.id)">
                <div>
                  <h3 class="text-xl font-semibold text-gray-900">
                    Behandelaar: {{ employees[record.employeeId] ?? 'Onbekend medewerker' }}
                  </h3>
                  <p class="text-sm text-gray-500">{{ formatDate(record.createdAt) }}</p>
                </div>
                <span class="text-gray-500 text-lg">
                  {{ isOpen(record.id) ? '−' : '+' }}
                </span>
              </div>

              <div v-show="isOpen(record.id)" class="bg-white border-t border-gray-200">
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
        </template>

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
    employees,
    hasAccess,
    patientId,
    selectedMonth,
    availableMonths,
    filteredRecords,
    openIds,
    toggle,
    isOpen
  } = useMedicalRecords()
</script>
