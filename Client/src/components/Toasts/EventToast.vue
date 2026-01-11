<script lang="ts" setup>
import Toast from './Toast.vue';
import { useRouter } from 'vue-router';

const props = defineProps<{
  title: string
  start: Date | undefined
  end: Date | undefined
  treatment: string | undefined
  specialism: string | undefined
  appointmentId?: number // <-- add this prop
}>()

const emit = defineEmits<{
  (e: 'close'): void
}>()

const user = JSON.parse(localStorage.getItem('user') ?? '{}');
const router = useRouter();

function formatTime(date: Date | undefined) {
  if (!date) return ''
  return date.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit', hour12: false })
}

function afronden() {
  if (props.appointmentId) {
    router.push(`/specialist/appointment/${props.appointmentId}`);
  }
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
        <button
          v-if="user.roles?.includes('SPEC') && props.appointmentId"
          class="afronden-btn"
          @click="afronden"
        >Afronden</button>
      </div>
    </div>
  </Toast>
</template>

<style scoped>
.afronden-btn {
  background-color: #42b983;
  color: white;
  border: none;
  border-radius: 4px;
  padding: 6px 16px;
  cursor: pointer;
  font-weight: 600;
  margin-top: 16px;
  transition: background 0.2s;
}
.afronden-btn:hover {
  background-color: #369970;
}
</style>
