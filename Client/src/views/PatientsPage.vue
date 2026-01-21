<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header v-if="user.roles.includes('GP')" title="Huisarts" :roles="user.roles" />
    <Header v-else-if="user.roles.includes('SPEC')" title="Specialist" :roles="user.roles" />

    <main class="grow p-6 w-full max-w-auto mx-auto">
      <button type="button"
              @click="goBackToDashboard"
              class="px-4 py-2 text-sm font-semibold bg-red-800 text-white rounded-full hover:bg-red-700 transition-colors duration-200 mb-6">
        Terug naar Dashboard
      </button>

      <div class="flex flex-col md:flex-row justify-between pb-6 pt-6 gap-2">
        <input v-model="searchQueryNameId"
               type="text"
               placeholder="Zoek patiënt op via Naam of Id"
               class="w-full md:w-1/3 px-3 py-2 text-sm border rounded-lg shadow-sm focus:ring-2 focus:ring-red-900 focus:outline-none" />

        <input v-model="searchQueryDob"
               type="text"
               placeholder="Zoek op geboortedatum (DD-MM-JJJJ)"
               class="w-full md:w-1/3 px-3 py-2 text-sm border rounded-lg shadow-sm focus:ring-2 focus:ring-red-900 focus:outline-none" />

        <select v-model="filterInsurer"
                class="w-full md:w-1/4 px-3 py-2 text-sm border rounded-lg shadow-sm focus:ring-2 focus:ring-red-900 focus:outline-none">
          <option value="">Alle verzekeraars</option>
          <option v-for="insurer in insurers" :key="insurer.id" :value="insurer.id">
            {{ insurer.name }}
          </option>
        </select>
      </div>

      <!-- Tabel met patiënten -->
      <div class="overflow-x-auto bg-white shadow rounded-lg">
        <table class="w-full table-auto">
          <thead class="bg-red-800 text-white">
            <tr>
              <th class="px-4 py-2 text-left">Naam</th>
              <th class="px-4 py-2 text-left">Leeftijd</th>
              <th class="px-4 py-2 text-left">Geboortedatum</th>
              <th class="px-4 py-2 text-left">Geslacht</th>
              <th class="px-4 py-2 text-left">Verzekeraar</th>
              <th v-if="user.roles.includes('GP')" class="px-4 py-2 text-left">
                Resultaten
              </th>
              <th class="px-4 py-2 text-left">Dossiers</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="patient in filteredPatients"
                :key="patient.id"
                :class="[ 'hover:bg-gray-100', 'transition-colors', 'cursor-pointer', { 'bg-yellow-50': searchQueryDob && isDobMatch(patient) } ]"
                role="button"
                :title="searchQueryDob && isDobMatch(patient) ? 'Geboortedatum matcht filter' : ''">
              <td class="px-4 py-2">
                <div class="flex items-baseline gap-2">
                  <span>{{ patient.firstName }} {{ patient.lastName }}</span>
                  <span class="text-xs text-gray-400">#{{ patient.id }}</span>
                </div>
              </td>
              <td class="px-4 py-2">{{ getAge(patient.dateOfBirth) }}</td>
              <td :class="['px-4 py-2 text-sm', searchQueryDob && isDobMatch(patient) ? 'text-gray-800 font-semibold' : 'text-gray-600']">{{ formatDateForLabel(patient.dateOfBirth) }}</td>
              <td class="px-4 py-2">{{ getGender(patient.gender) }}</td>
              <td class="px-4 py-2">{{ getInsurerName(patient.insurerId) }}</td>
              <td v-if="user.roles.includes('GP')" class="px-4 py-2">
                <button @click.stop="goToResults(patient.id)"
                        class="px-3 py-1 text-xs font-semibold text-white bg-red-800 rounded-full hover:bg-red-700 transition-colors"
                        :data-testid="`btn-view-results-${patient.id}`">
                  Onderzoeksresultaten bekijken
                </button>
              </td>
              <td class="px-4 py-2">
                <button @click.stop="goToDossiers(patient.id)"
                        class="px-3 py-1 text-xs font-semibold text-white bg-red-800 rounded-full hover:bg-red-700 transition-colors"
                        :data-testid="`btn-view-dossiers-${patient.id}`">
                  Medisch dossier bekijken
                </button>
              </td>
            </tr>
            <tr v-if="filteredPatients.length === 0">
              <td colspan="5" class="text-center py-4 text-gray-500">Geen patiënten gevonden</td>
            </tr>
          </tbody>
        </table>
      </div>
    </main>
  </div>
 </template>

 <script setup lang="ts">
  import { useRouter } from 'vue-router'

  import Header from '@/components/Header.vue'
  import { usePatients } from '@/components/composeables/UsePatients'

  const router = useRouter()
  const user = JSON.parse(localStorage.getItem("user") ?? "[]")

   const {
     patients,
     insurers,
     searchQueryNameId,
     searchQueryDob,
     filterInsurer,
     filteredPatients,
     formatDateForLabel,
     formatDateForFilter,
     isDobMatch,
     getAge,
     getGender,
     getInsurerName,
     goToResults,
     goToDossiers,
     fetchData,
     goBackToDashboard
  } = usePatients(user)
 </script>
