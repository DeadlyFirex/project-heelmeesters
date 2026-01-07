<template>
  <div class="flex justify-between items-center mt-6 gap-2">
    <span>Pagina {{ currentPage }} van {{ totalPages }}</span>

    <div class="flex gap-2">
      <button @click="$emit('go', 1)" :disabled="currentPage === 1">
        Eerste
      </button>

      <button @click="$emit('go', currentPage - 1)" :disabled="currentPage === 1">
        Vorige
      </button>

      <button
        @click="$emit('go', currentPage + 1)"
        :disabled="currentPage === totalPages"
      >
        Volgende
      </button>

      <button
        @click="$emit('go', totalPages)"
        :disabled="currentPage === totalPages"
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
