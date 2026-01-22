<script lang="ts" setup>
import Toast from './Toast.vue';
import { useRouter } from 'vue-router';
import { ref, computed } from 'vue';

const props = defineProps<{
  title: string
  start: Date | undefined
  end: Date | undefined
  treatment: string | undefined
  specialism: string | undefined
  appointmentId?: number
}>()

const emit = defineEmits<{
  (e: 'close'): void
}>()

const user = JSON.parse(localStorage.getItem('user') ?? '{}');
const router = useRouter();
const isHovered = ref(false);
const isFocused = ref(false);

function formatTime(date: Date | undefined) {
  if (!date) return ''
  return date.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit', hour12: false })
}

function Complete() {
  if (props.appointmentId) {
    router.push(`/specialist/appointment/${props.appointmentId}`);
  }
}

const buttonStyle = computed(() => ({
  backgroundColor: isHovered.value || isFocused.value ? '#369970' : '#42b983',
  color: 'white',
  border: 'none',
  borderRadius: '4px',
  padding: '6px 16px',
  cursor: 'pointer',
  fontWeight: '600',
  marginTop: '16px',
  transition: 'background 0.2s, box-shadow 0.2s',
  outline: isFocused.value ? '2px solid #42b983' : 'none',
  outlineOffset: '2px',
  boxShadow: isFocused.value ? '0 0 0 3px rgba(66, 185, 131, 0.4)' : 'none'
}))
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
        <button
          v-if="user.roles?.includes('SPEC') && props.appointmentId"
          :style="buttonStyle"
          @click="Complete"
          @mouseenter="isHovered = true"
          @mouseleave="isHovered = false"
          @focus="isFocused = true"
          @blur="isFocused = false"
        >Afronden</button>
      </div>
    </div>
  </Toast>
</template>
