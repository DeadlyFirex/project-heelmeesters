<template>
  <button
    :type="button"
    class="w-full py-3 rounded-lg text-white font-semibold focus:outline-none focus:ring-2 focus:ring-red-900 cursor-pointer"
    :class="variantClass"
  >
    <slot />
  </button>
</template>

<script setup lang="ts">
const props = defineProps<{
  type?: 'button' | 'submit' | 'reset'
  variant?: 'primary' | 'secondary'
}>()

const variantClass = props.variant === 'secondary'
  ? 'bg-gray-500 hover:brightness-95'
  : 'bg-[#8B0000] hover:brightness-95'
</script>

<style scoped>
button:focus {
  outline: 3px solid rgba(139, 0, 0, 0.12);
}
</style>
