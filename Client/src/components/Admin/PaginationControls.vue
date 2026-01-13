<template>
  <div class="flex flex-col sm:flex-row justify-between items-center mt-6 gap-4">
    <span class="text-sm text-gray-600">
      Pagina <span class="font-semibold">{{ currentPage }}</span>
      van <span class="font-semibold">{{ totalPages }}</span>
    </span>

    <div class="flex gap-2">
      <button
        @click="$emit('go', 1)"
        :disabled="currentPage === 1"
        class="px-3 py-1.5 rounded-md text-sm font-medium border
               bg-white text-gray-700
               hover:bg-gray-100
               disabled:opacity-50 disabled:cursor-not-allowed"
      >
        Eerste
      </button>

      <button
        @click="$emit('go', currentPage - 1)"
        :disabled="currentPage === 1"
        class="px-3 py-1.5 rounded-md text-sm font-medium border
               bg-white text-gray-700
               hover:bg-gray-100
               disabled:opacity-50 disabled:cursor-not-allowed"
      >
        Vorige
      </button>

      <button
        @click="$emit('go', currentPage + 1)"
        :disabled="currentPage === totalPages"
        class="px-3 py-1.5 rounded-md text-sm font-medium border
               bg-white text-gray-700
               hover:bg-gray-100
               disabled:opacity-50 disabled:cursor-not-allowed"
      >
        Volgende
      </button>

      <button
        @click="$emit('go', totalPages)"
        :disabled="currentPage === totalPages"
        class="px-3 py-1.5 rounded-md text-sm font-medium border
               bg-white text-gray-700
               hover:bg-gray-100
               disabled:opacity-50 disabled:cursor-not-allowed"
      >
        Laatste
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  currentPage: number
  totalPages: number
}>()

defineEmits<{
  (e: 'go', page: number): void
}>()
</script>
