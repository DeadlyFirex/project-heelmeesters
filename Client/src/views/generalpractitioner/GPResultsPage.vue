<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Huisarts" />

    <main class="flex-grow p-6 w-full max-w-4xl mx-auto space-y-6">

      <!-- Terugknop -->
      <button type="button"
              @click="$router.push('/generalpractitioner/patients')"
              class="px-4 py-2 text-sm font-semibold bg-red-800 text-white rounded-full hover:bg-red-700 transition-colors">
        Terug naar patiënten
      </button>

      <!-- Titel -->
      <h1 class="text-3xl font-bold text-gray-800">
        Onderzoeksresultaten
      </h1>

      <!-- Geen toegang -->
      <div v-if="!hasAccess"
           class="bg-red-50 border border-red-200 text-red-700 p-6 rounded-xl">
        U heeft geen toegang tot deze gegevens
      </div>

      <!-- Resultaten -->
      <div v-else class="space-y-4">
        <div v-for="result in results"
             :key="result.id"
             class="bg-white p-6 rounded-xl shadow">
          <div class="flex justify-between items-center mb-2">
            <h2 class="font-semibold text-gray-800">
              Consult bij specialist #{{ result.specialistId }}
            </h2>
            <span class="text-sm text-gray-500">
              {{ formatDate(result.startTime) }}
            </span>
          </div>

          <p class="text-gray-700">
            {{ result.result }}
          </p>
        </div>

        <p v-if="results.length === 0"
           class="text-gray-500 italic">
          Geen onderzoeksresultaten beschikbaar.
        </p>
      </div>

    </main>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRoute } from 'vue-router'
import Header from '../../components/Header.vue'

const route = useRoute()
const patientId = Number(route.params.id)

/**
 * TEMP: toegangscontrole (dummy)
 * later vervangen door backend check behandelrelatie
 */
const hasAccess = ref(true)

/**
 * TEMP: dummy onderzoeksresultaten (appointments)
 */
const results = ref([
  {
    id: 1,
    patientId,
    specialistId: 37,
    startTime: '2025-10-20T09:00:00',
    result: 'Consult afgerond, aanvullend onderzoek aanbevolen.'
  },
  {
    id: 2,
    patientId,
    specialistId: 12,
    startTime: '2025-11-05T14:30:00',
    result: 'MRI-scan toont geen afwijkingen.'
  }
])

function formatDate(date: string) {
  return new Date(date).toLocaleDateString('nl-NL')
}
</script>
