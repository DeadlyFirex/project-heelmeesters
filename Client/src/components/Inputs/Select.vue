<script setup lang="ts">
  const props = defineProps<{
    id: string
    label?: string | null
    data: { id: number, value: string }[]
    noLabel?: boolean
    modelValue?: number | null
  }>()

  const emit = defineEmits<{
    (e: 'update:modelValue', val: number | null): void
  }>()

  function onChange(e: Event) {
    const val = (e.target as HTMLSelectElement).value
    emit('update:modelValue', val === '' ? null : Number(val))
  }
</script>

<template>
    <div>
        <label v-if="!noLabel" :for="id" class="block text-sm mb-1 font-medium">{{label}}</label>
        <select :id="id" :value="modelValue ?? ''" @change="onChange" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
          <option hidden value=""></option>
          <option v-for="option in data" :value="option.id">{{ option.value }}</option>
        </select>
      </div>
</template>