<script setup lang="ts">
  import { computed } from 'vue';

  const props = defineProps<{
      startTime: Date
      endTime: Date
      duration: number | null
      disabled: boolean
  }>()

  const emit = defineEmits<{
    (e: 'select', payload: { start: Date, end: Date }): void
  }>()

  const slotHeight = computed(() => (props.duration ?? 0) * 2)
  
  const times = `${formatTime(props.startTime)} - ${formatTime(props.endTime)}`

  function formatTime(time: Date){
    return `${time.getHours().toString().padStart(2,'0')}:${time.getMinutes().toString().padStart(2,'0')}`
  }

  function handleClick() {
    emit('select', { start: props.startTime, end: props.endTime })
  }

  function handleKeyDown(event: KeyboardEvent) {
    if (props.disabled) return

    if (event.key === 'Enter' || event.key === ' ') {
      event.preventDefault()
      handleClick()
  }
}
</script>

<template>
    <div 
      role="button"
      class="p-1 rounded mb-1 text-sm shadow-sm flex items-center justify-center transition-colors select-none"
      :class="[
        disabled
          ? 'bg-gray-200 text-gray-400 cursor-not-allowed pointer-events-none'
          : 'bg-red-100 text-black cursor-pointer hover:bg-red-200'
      ]"
      :style="{ height: `${slotHeight}px` }"
      @click="handleClick"
      @keydown="handleKeyDown"
      tabindex="0">
        {{times}}
    </div>
</template>