<template>
  <div class="flex flex-col text-left">
    <label :for="id" class="text-sm font-medium text-black mb-1">
      {{ label }}
    </label>

    <select
      :id="id"
      :value="modelValue"
      @change="$emit('update:modelValue', ($event.target as HTMLSelectElement).value)"
      class="border border-gray-300 rounded-lg p-2.5 bg-white text-black focus:outline-none focus:ring-2 focus:ring-red-900 focus:border-transparent transition-shadow"
      :class="{ 'border-red-500': error }"
    >
      <option value="" disabled selected>Selecteer een optie...</option>

      <option v-for="option in options" :key="option.id" :value="option.id">
        {{ option.name }}
      </option>
    </select>

    <p v-if="error" class="text-red-600 text-xs mt-1">{{ error }}</p>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  id: string
  label: string
  modelValue: string | number
  options: { id: number; name: string }[]
  error?: string
}>()

defineEmits(['update:modelValue'])
</script>
