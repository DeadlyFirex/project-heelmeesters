<template>
  <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
    <!-- Type filter -->
    <select
      class="border p-2"
      :value="filterType"
      @change="$emit('update:filterType', parseType($event))"
    >
      <option value="">Alle types</option>
      <option v-for="(label, key) in auditTypeLabels" :key="key" :value="key">
        {{ label }}
      </option>
    </select>

    <!-- Date filter -->
    <input
      type="date"
      class="border p-2"
      :value="filterDate"
      @input="$emit('update:filterDate', parseDate($event))"
    />

    <!-- Text filter -->
    <input
      type="text"
      placeholder="Zoek in details"
      class="border p-2"
      :value="filterText"
      @input="$emit('update:filterText', parseText($event))"
    />
  </div>
</template>

<script setup lang="ts">
// Props
defineProps<{
  filterType: number | ''
  filterText: string
  filterDate: string
  auditTypeLabels: Record<number, string>
}>()

// Emits
defineEmits([
  'update:filterType',
  'update:filterText',
  'update:filterDate'
])

function parseType(event: Event): number | '' {
  const target = event.target as HTMLSelectElement
  return target.value === '' ? '' : Number(target.value)
}

function parseDate(event: Event): string {
  const target = event.target as HTMLInputElement
  return target.value
}

function parseText(event: Event): string {
  const target = event.target as HTMLInputElement
  return target.value
}
</script>
