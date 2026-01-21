<template>
  <div class="flex items-center gap-4 mb-4 bg-red-50 rounded-lg p-3 shadow-sm w-full max-w-6xl justify-center">
    <button
      class="py-1 px-3 bg-red-700 text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed"
      :disabled="!canGoPrevWeek"
      @click="$emit('prevWeek')"
    >
      Vorige week
    </button>

    <p class="text-red-900 font-semibold text-center">{{ selectedMonth }} / {{ selectedYear }}</p>

    <button
      class="py-1 px-3 bg-red-700 text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed"
      :disabled="!canGoNextWeek"
      @click="$emit('nextWeek')"
    >
      Volgende week
    </button>
  </div>
</template>

<script setup lang="ts">
const props = defineProps<{
  selectedMonth: string
  selectedYear: number
  canGoPrevWeek: boolean
  canGoNextWeek: boolean
}>()
</script>
