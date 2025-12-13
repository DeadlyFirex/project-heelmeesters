<template>
  <Button
    v-bind="attrs"
    class="w-auto! bg-red-600 hover:bg-red-500 px-4 py-1.5 rounded-lg transition-all duration-300 text-white font-semibold shadow-md hover:shadow-lg hover:scale-105 transform"
  >
    Log uit
  </Button>
</template>

<script setup lang="ts">
import { useAttrs } from 'vue'
import Button from './Button.vue'

const attrs = useAttrs()

</script>