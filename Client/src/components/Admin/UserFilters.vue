<template>
  <div class="flex flex-col sm:flex-row gap-4 mb-4 w-full">
    <!-- Filter op ID -->
    <input
      type="number"
      :value="filterId ?? ''"
      @input="onFilterId"
      placeholder="Filter op ID"
      class="border border-gray-300 rounded px-3 py-2 w-full sm:w-1/4
             focus:outline-none focus:ring-2 focus:ring-blue-400"
    />

    <!-- Filter op email -->
    <input
      type="text"
      :value="filterEmail"
      @input="onFilterEmail"
      placeholder="Filter op email"
      class="border border-gray-300 rounded px-3 py-2 w-full sm:w-1/4
             focus:outline-none focus:ring-2 focus:ring-blue-400"
    />

    <!-- Filter op rol -->
    <select
      :value="filterRole"
      @change="onFilterRole"
      class="border border-gray-300 rounded px-3 py-2 w-full sm:w-1/4
             focus:outline-none focus:ring-2 focus:ring-blue-400"
    >
      <option value="">Alle rollen</option>
      <option
        v-for="role in roles"
        :key="role.Code"
        :value="role.Name"
      >
        {{ role.Name }}
      </option>
    </select>
  </div>
</template>

<script setup lang="ts">
import type { Role } from '@/types/role'

/* =======================
   Props
======================= */
defineProps<{
  roles: Role[]
  filterId: number | null
  filterEmail: string
  filterRole: string
}>()

/* =======================
   Emits (v-model)
======================= */
const emit = defineEmits<{
  (e: 'update:filterId', value: number | null): void
  (e: 'update:filterEmail', value: string): void
  (e: 'update:filterRole', value: string): void
}>()

/* =======================
   Event handlers
======================= */
function onFilterId(event: Event) {
  const target = event.target as HTMLInputElement | null
  const value = target?.value
  emit('update:filterId', value ? Number(value) : null)
}

function onFilterEmail(event: Event) {
  const target = event.target as HTMLInputElement
  emit('update:filterEmail', target.value)
}

function onFilterRole(event: Event) {
  const target = event.target as HTMLSelectElement
  emit('update:filterRole', target.value)
}
</script>
