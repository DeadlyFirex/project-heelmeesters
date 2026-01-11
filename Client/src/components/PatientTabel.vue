<template>
  <table class="w-full table-auto border-collapse border border-gray-300">
    <thead>
      <tr class="bg-gray-100">
        <th class="border p-2 cursor-pointer" @click="$emit('sort', 'id')">ID</th>
        <th class="border p-2 cursor-pointer" @click="$emit('sort', 'firstName')">Naam</th>
        <th class="border p-2 cursor-pointer" @click="$emit('sort', 'email')">Email</th>
        <th class="border p-2 cursor-pointer" @click="$emit('sort', 'dateOfBirth')">Geboortedatum</th>
        <th class="border p-2">Acties</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="patient in patients" :key="patient.id" class="hover:bg-gray-50">
        <td class="border p-2">{{ patient.id }}</td>
        <td class="border p-2">{{ patient.firstName }} {{ patient.lastName }}</td>
        <td class="border p-2">{{ patient.email }}</td>
        <td class="border p-2">{{ formatDate(patient.dateOfBirth) }}</td>
        <td class="border p-2">
          <button
            class="bg-red-500 text-white px-3 py-1 rounded hover:bg-red-600"
            @click="$emit('anonymize', patient.id)"
          >
            Anonimiseer
          </button>
        </td>
      </tr>
      <tr v-if="patients.length === 0">
        <td class="border p-2 text-center" colspan="5">Geen patiënten gevonden.</td>
      </tr>
    </tbody>
  </table>
</template>

<script setup lang="ts">
import type { Patient } from '@/components/composeables/AnonymizePatients'

defineProps<{
  patients: Patient[]
  formatDate: (date: string) => string
}>()

// Emits:
// - 'sort' => als kolomkop wordt aangeklikt
// - 'anonymize' => als anonimiseer-knop wordt aangeklikt
</script>
