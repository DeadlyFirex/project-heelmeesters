<script setup lang="ts">
import { computed } from 'vue';


const props = defineProps<{
    startTime: Date
    endTime: Date
    duration: number | null
}>()

const emit = defineEmits<{
  (e: 'select', payload: { start: Date, end: Date }): void
}>()

const slotHeight = computed(() => (props.duration ?? 0) * 2)

function handleClick() {
  emit('select', { start: props.startTime, end: props.endTime })

  console.log({ start: props.startTime, end: props.endTime })
}
</script>

<template>
    <div 
        class="bg-red-100 text-black p-1 rounded mb-1 text-sm shadow-sm flex items-center justify-center cursor-pointer hover:bg-red-200 transition-colors select-none"
        :style="{ height: `${slotHeight}px` }"
        @click="handleClick"
        tabindex="1"
    >
        {{ startTime.getHours().toString().padStart(2,'0') }}:{{ startTime.getMinutes().toString().padStart(2,'0') }} -
        {{ endTime.getHours().toString().padStart(2,'0') }}:{{ endTime.getMinutes().toString().padStart(2,'0') }}
    </div>
</template>