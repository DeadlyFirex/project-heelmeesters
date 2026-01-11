<script lang="ts" setup>
import Toast from './Toast.vue';

const props = defineProps<{
  title: string
  start: Date | undefined
  end: Date | undefined
  treatment: string | undefined
  specialism: string | undefined
}>()

const emit = defineEmits<{
  (e: 'close'): void
}>()

function formatTime(date: Date | undefined) {
  if (!date) return ''
  return date.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit', hour12: false })
}
</script>

<template>
  <Toast @close="emit('close')">
    <div
      role="alert"
      aria-live="assertive"
      aria-atomic="true"
      :aria-label="`Afspraak met ${props.title}, ${props.treatment}, ${props.specialism}, van ${formatTime(props.start)} tot ${formatTime(props.end)}`"
    >
      <div aria-hidden="true">
        <p class="text-sm text-gray-800">
          {{ formatTime(props.start) }} - {{ formatTime(props.end) }}
        </p>
        <p class="font-semibold text-base mt-0.5">
          Afspraak met {{ props.title }}
        </p>
        <p class="font-semibold text-base mt-0.5">
          {{ props.treatment }}
        </p>
        <p class="text-gray-400 text-base mt-0.5">
          {{ props.specialism }}
        </p>
      </div>
    </div>
  </Toast>
</template>
