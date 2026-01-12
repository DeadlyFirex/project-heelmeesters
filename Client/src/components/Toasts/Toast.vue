<script lang="ts" setup>
import { ref, onMounted, onBeforeUnmount } from 'vue'

// Props inclusief optionele x/y posities
const props = defineProps<{
  autoclose?: boolean
}>()

const emit = defineEmits<{
  (e: 'close'): void
}>()

let timer: ReturnType<typeof setTimeout> | null = null

onMounted(() => {
  lastFocusedElement = document.activeElement
  closeButton.value?.focus()

  if (props.autoclose) {
    timer = setTimeout(() => emit('close'), 5000)
  }
})

onBeforeUnmount(() => {
  if (timer) clearTimeout(timer)
})

function close() {
  if (timer) clearTimeout(timer)
  emit('close')
}

const closeButton = ref<HTMLElement | null>(null)
let lastFocusedElement: any = null

onBeforeUnmount(() => {
  lastFocusedElement?.focus()
})
</script>

<template>
  <div class="z-50">
    <div class="relative flex items-center justify-between bg-white border border-black text-black px-4 py-3 rounded-lg shadow-md min-w-[220px] max-w-xs transition transform duration-300 ease-out animate-fade-in"
        role="dialog"
        aria-modal="true"
        aria-label="Melding"
        @keydown.tab.prevent
    >
      <slot></slot>
      <button
        v-if="!autoclose"
        class="absolute top-2 right-2 text-black font-bold text-lg hover:opacity-70 transition"
        @click="close"
        ref="closeButton"
        aria-label="Afspraak overzicht sluiten"
      >
        ✕
      </button>
    </div>
  </div>
</template>

<style scoped>
@keyframes fade-in {
  from { opacity: 0; transform: translateY(-10px); }
  to { opacity: 1; transform: translateY(0); }
}

.animate-fade-in {
  animation: fade-in 0.3s ease-out;
}
</style>
