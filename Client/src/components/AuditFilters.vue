<script setup lang="ts">
defineProps<{
  searchQuery: string,
  selectedType: number | '',
  uniqueTypes: number[],
  formatAuditType: (type: number) => string
}>()

defineEmits(['update:searchQuery', 'update:selectedType'])
</script>

<template>
  <div class="bg-white p-4 rounded-t-lg border flex gap-4 w-[30vw]">
    <input :value="searchQuery"
           @input="$emit('update:searchQuery', ($event.target as HTMLInputElement).value)"
           placeholder="Zoek in omschrijving..."
           class="w-full px-3 py-2 border rounded-md" />

    <select :value="selectedType"
            @change="$emit('update:selectedType', Number(($event.target as HTMLSelectElement).value))"
            class="w-48 px-3 py-2 border rounded-md">
      <option value="">Alle Actietypes</option>
      <option v-for="type in uniqueTypes" :key="type" :value="type">
        {{ formatAuditType(type) }}
      </option>
    </select>
  </div>
</template>
