<template>
  <div class="flex flex-wrap gap-6 justify-center mb-8 w-full max-w-2xl">
    <div class="flex flex-col flex-1 min-w-[200px]">
      <label class="font-medium mb-2 text-gray-700">Filter op Patiënt</label>
      <input
        v-model="patientSearchLocal"
        type="text"
        placeholder="Naam van de patiënt..."
        class="px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400 focus:border-blue-400"
      />
    </div>

    <div class="flex flex-col flex-1 min-w-[200px]">
      <label class="font-medium mb-2 text-gray-700">Filter op Specialist</label>
      <input
        v-model="employeeSearchLocal"
        type="text"
        placeholder="Naam van de specialist..."
        class="px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-400 focus:border-blue-400"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'

const props = defineProps<{
  patientSearch: string
  employeeSearch: string
}>()

const emit = defineEmits<{
  (e: 'update:patientSearch', value: string): void
  (e: 'update:employeeSearch', value: string): void
}>()

const patientSearchLocal = ref(props.patientSearch)
const employeeSearchLocal = ref(props.employeeSearch)

watch(patientSearchLocal, (val) => emit('update:patientSearch', val))
watch(employeeSearchLocal, (val) => emit('update:employeeSearch', val))
</script>
