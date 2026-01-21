<template>
  <div class="flex justify-center mt-8 gap-3">
    <button
      @click="$emit('prev')"
      :disabled="currentPage === 1"
      class="px-4 py-2 bg-blue-500 text-white rounded-lg disabled:opacity-50 hover:bg-blue-600 transition"
    >
      Vorige
    </button>
    <span class="px-3 py-2 text-gray-700 font-medium">{{ currentPage }} / {{ totalPages }}</span>
    <button
      @click="$emit('next')"
      :disabled="currentPage === totalPages"
      class="px-4 py-2 bg-blue-500 text-white rounded-lg disabled:opacity-50 hover:bg-blue-600 transition"
    >
      Volgende
    </button>
  </div>
</template>

<script setup lang="ts">

const props = defineProps<{
  currentPage: number
  totalPages: number
}>()

const emit = defineEmits<{
  (e: 'next'): void
  (e: 'prev'): void
}>()
</script>
