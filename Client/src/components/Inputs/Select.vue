<script setup lang="ts">
const props = defineProps<{
  id: string
  label?: string | null
  noLabel?: boolean
}>()

</script>

<template>
    <div>
        <label v-if="!noLabel" :for="id" class="block text-sm mb-1 font-medium">{{label}}</label>
        <select :id="id" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
          <option hidden value=""></option>

        </select>
      </div>
</template>