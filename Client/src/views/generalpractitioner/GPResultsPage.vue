<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Huisarts" :roles="user.roles"></Header>

    <main class="grow p-6 w-full max-w-4xl mx-auto space-y-6">

      <button type="button"
              @click="$router.push('/generalpractitioner/patients')"
              class="px-4 py-2 text-sm font-semibold bg-red-800 text-white rounded-full hover:bg-red-700 transition-colors">
        Terug naar patiënten
      </button>

      <h1 class="text-3xl font-bold text-gray-800">
        Onderzoeksresultaten
      </h1>

      <div v-if="!hasAccess"
           class="bg-red-50 border border-red-200 text-red-700 p-6 rounded-xl"
           data-testid="access-denied">
        U heeft geen toegang tot deze gegevens
      </div>

      <div v-else class="space-y-4">
        <div v-for="result in results"
             :key="result.id"
             class="bg-white p-6 rounded-xl shadow"
             data-testid="result-card">
          <div class="flex justify-between items-center mb-2">
            <h2 class="font-semibold text-gray-800">
              Consult bij
              {{ specialistsById[result.specialistId]?.firstName }}
              {{ specialistsById[result.specialistId]?.lastName }}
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
           class="text-gray-500 italic"
           data-testid="no-results">
          Geen onderzoeksresultaten beschikbaar.
        </p>
      </div>

    </main>
  </div>
</template>

<script setup lang="ts">
  import Header from '../../components/Header.vue'
  import { useResults } from '@/components/composeables/UseResults'

  const user = JSON.parse(localStorage.getItem("user") ?? "[]")

  const {
    results,
    hasAccess,
    isLoading,
    formatDate,
    specialistsById
  } = useResults()
</script>

