<template>
  <div class="flex flex-col m-4">
    <label :for="id" class="block text-sm mb-1">{{ label }}</label>
    <input
      :id="id"
      :type="type"
      :value="modelValue"
      @input="updateValue"
      :placeholder="placeholder"
      class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900"
    />
    <p v-if="helperText" class="text-xs text-gray-500 mt-1">{{ helperText }}</p>
  </div>
</template>

<script setup lang="ts">
import { defineProps, defineEmits } from 'vue'

const props = defineProps<{
  id: string
  label: string
  type?: string
  placeholder?: string
  helperText?: string
  modelValue: string
}>()

const emits = defineEmits<{
  (e: 'update:modelValue', value: string): void
}>()

function updateValue(event: Event) {
  const target = event.target as HTMLInputElement
  emits('update:modelValue', target.value)  // emit voor v-model ondersteuning
}
</script>

<style scoped>
input:focus {
  outline: 3px solid rgba(139, 0, 0, 0.12);
}
</style>
