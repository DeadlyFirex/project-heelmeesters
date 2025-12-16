<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Huisarts" />

    <main class="flex-grow p-6 w-full max-w-auto mx-auto">
      <button
        type="button"
        @click="$router.push('/generalpractitioner/dashboard')"
        class="px-4 py-2 text-sm font-semibold bg-red-800 text-white rounded-full hover:bg-red-700 transition-colors duration-200 mb-6"
      >
        Back to Dashboard
      </button>

      <div class="flex flex-col md:flex-row justify-between mb-6 gap-4">
        <input
          v-model="searchQuery"
          type="text"
          placeholder="Zoek patiënt op naam of id"
          class="w-full md:w-1/2 px-3 py-2 text-sm border rounded-lg shadow-sm focus:ring-2 focus:ring-red-900 focus:outline-none"
        />

        <select
          v-model="filterInsurer"
          class="w-full md:w-1/4 px-3 py-2 text-sm border rounded-lg shadow-sm focus:ring-2 focus:ring-red-900 focus:outline-none"
        >
          <option value="">Alle verzekeraars</option>
          <option v-for="insurer in insurers" :key="insurer.id" :value="insurer.id">
            {{ insurer.name }}
          </option>
        </select>

        <div class="w-full md:w-1/4 flex items-end gap-2">
          <input
            id="dob-exact"
            v-model="filterDobExact"
            type="text"
            placeholder="Zoek op geboortedatum"
            inputmode="numeric"
            class="w-full px-3 py-2 text-sm border rounded-lg shadow-sm focus:ring-2 focus:ring-red-900 focus:outline-none"
            aria-label="Geboortedatum exact"
            title="gebruik DD-mm-YYYY"
          />
          <button
            v-if="filterDobExact"
            @click.stop="clearDobFilters"
            type="button"
            class="text-sm text-red-800 hover:text-red-600"
            title="Wis geboortedatum filter"
          >Wis</button>
        </div>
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
            </tr>
          </thead>
          <tbody>
            <tr
              v-for="patient in filteredPatients"
              :key="patient.id"
              :class="[ 'hover:bg-gray-100', 'transition-colors', 'cursor-pointer', { 'bg-yellow-50': filterDobExact && isDobEqual(patient) } ]"
              @click="goToPatient(patient.id)"
              role="button"
              :title="filterDobExact && isDobEqual(patient) ? 'Geboortedatum is exact gelijk aan filter' : ''"
            >
               <td class="px-4 py-2">
                 <div class="flex items-baseline gap-2">
                   <span>{{ patient.firstName }} {{ patient.lastName }}</span>
                   <span class="text-xs text-gray-400">#{{ patient.id }}</span>
                 </div>
               </td>
               <td class="px-4 py-2">{{ getAge(patient.dateOfBirth) }}</td>
               <td :class="['px-4 py-2 text-sm', filterDobExact && isDobEqual(patient) ? 'text-gray-800 font-semibold' : 'text-gray-600']">{{ formatDateForLabel(patient.dateOfBirth) }}</td>
               <td class="px-4 py-2">{{ getGender(patient.gender) }}</td>
               <td class="px-4 py-2">{{ getInsurerName(patient.insurerId) }}</td>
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
 import { ref, computed, onMounted } from 'vue'
 import { useRouter } from 'vue-router'
 import Header from '@/components/Header.vue'
 import axios from 'axios'

 const router = useRouter()
 const patients = ref<any[]>([])
 const insurers = ref<any[]>([])
 const searchQuery = ref('')
 const filterInsurer = ref('')
 const filterDobExact = ref('')

 // Helper: formatteer datum naar NL-notatie of streepje
 function formatDateForLabel(dateStr: string) {
   if (!dateStr) return '—'
   try {
     const d = new Date(dateStr)
     return d.toLocaleDateString('nl-NL')
   } catch {
     return dateStr
   }
 }

 function clearDobFilters() {
   filterDobExact.value = ''
 }

 const token = JSON.parse(localStorage.getItem('user') ?? '{}').token
 const headers = { Authorization: `Bearer ${token}` }
 const API_BASE_URL = 'http://localhost:8080'

 // Ophalen van patiënten en verzekeraars
 onMounted(async () => {
   try {
     const patientsRes = await axios.get(`${API_BASE_URL}/employee/own/patients`, { headers })
     patients.value = patientsRes.data

     const insurersRes = await axios.get(`${API_BASE_URL}/insurer/all`, { headers })
     insurers.value = insurersRes.data
   } catch (err) {
     console.error(err)
   }
 })

 // Computed: filter patiënten op zoekterm, verzekeraar en geboortedatum
 const filteredPatients = computed(() => {
   const q = searchQuery.value.trim()
   const qLower = q.toLowerCase()

   return patients.value.filter(p => {
       const matchesInsurer = filterInsurer.value ? p.insurerId === Number(filterInsurer.value) : true

       // Controleer geboortedatum exact filter (ingevulde tekst wordt flexibel geparsed)
       const dob = p.dateOfBirth ? new Date(p.dateOfBirth) : null
       const exactDate = filterDobExact.value ? parseFlexibleDate(filterDobExact.value) : null
       const matchesDobExact = exactDate ? (dob && isoDate(dob) === isoDate(exactDate)) : true

       // Zoek-logica: als query leeg is -> match, als query is 'id:123' of alleen cijfers -> zoek op id,
       // anders zoek op naam (voornaam + achternaam)
       let matchesSearch = true
       if (q) {
      const explicitId = qLower.startsWith('id:')
      const digitsOnly = /^\d+$/.test(q)
      const explicitDob = qLower.startsWith('dob:')
      const datePattern1 = /^\d{4}-\d{2}-\d{2}$/ // YYYY-MM-DD
      const datePattern2 = /^\d{1,2}[\-/]\d{1,2}[\-/]\d{2,4}$/ // DD-MM-YYYY or DD/MM/YYYY

      if (explicitId) {
        const id = Number(qLower.replace('id:', '').trim())
        matchesSearch = !isNaN(id) ? p.id === id : false
      } else if (digitsOnly) {
        matchesSearch = p.id === Number(q)
      } else if (explicitDob || datePattern1.test(q) || datePattern2.test(q)) {
        // zoek op exacte geboortedatum (negeer tijdonderdeel)
        const searchDate = parseFlexibleDate(explicitDob ? qLower.replace('dob:', '').trim() : q)
        if (!searchDate || !dob) {
          matchesSearch = false
        } else {
          matchesSearch = isoDate(dob) === isoDate(searchDate)
        }
      } else {
        matchesSearch = `${p.firstName} ${p.lastName}`.toLowerCase().includes(qLower)
      }
       }

    return matchesSearch && matchesInsurer && matchesDobExact
     })
   })

 // Parse veelgebruikte datumformaten naar Date (DD-MM-YYYY, DD/MM/YYYY, YYYY-MM-DD)
 function parseFlexibleDate(s: string): Date | null {
   if (!s) return null
   const trimmed = s.trim()
   // ISO
   if (/^\d{4}-\d{2}-\d{2}$/.test(trimmed)) return new Date(trimmed)

   // DD-MM-YYYY or DD/MM/YYYY
   const m = trimmed.match(/^(\d{1,2})[\-/](\d{1,2})[\-/](\d{2,4})$/)
   if (m) {
     let day = Number(m[1])
     let month = Number(m[2]) - 1
     let year = Number(m[3])
     if (year < 100) year += 1900
     return new Date(year, month, day)
   }

   // Last resort: let Date try to parse
   const d = new Date(trimmed)
   return isNaN(d.getTime()) ? null : d
 }

 function isoDate(d: Date) {
   return d.toISOString().slice(0, 10)
 }

 // Controleer of patiënt geboortedatum exact gelijk is aan filter (voor visuele highlight)
 function isDobEqual(p: any) {
   if (!p || !p.dateOfBirth) return false
   if (!filterDobExact.value) return false
   const dob = new Date(p.dateOfBirth)
   const exact = parseFlexibleDate(filterDobExact.value)
   if (!exact) return false
   return isoDate(dob) === isoDate(exact)
 }

 // Helpers
 function getAge(dob: string) {
   if (!dob) return '-'
   const birth = new Date(dob)
   const today = new Date()
   let age = today.getFullYear() - birth.getFullYear()
   const m = today.getMonth() - birth.getMonth()
   if (m < 0 || (m === 0 && today.getDate() < birth.getDate())) age--
   return age
 }

 function getGender(genderCode: number) {
   switch(genderCode) {
     case 1: return 'Man'
     case 2: return 'Vrouw'
     default: return '-'
   }
 }

 function getInsurerName(id: number) {
   const insurer = insurers.value.find(i => i.id === id)
   return insurer ? insurer.name : '-'
 }

 function goToPatient(id: number) {
   router.push(`/patient/${id}`)
 }
 </script>

 <style scoped>
 table th,
 table td {
   text-align: left;
 }
 </style>
