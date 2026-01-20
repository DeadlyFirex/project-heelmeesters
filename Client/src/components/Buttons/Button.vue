<template>
  <button
    :type="type"
    class="w-full py-3 rounded-lg font-semibold focus:outline-none focus:ring-2 focus:ring-red-900 transition-all"
    :class="[variantClass, $attrs.class]"
    v-bind="$attrs"
  >
    <slot />
  </button>
</template>

<script setup lang="ts">
const props = defineProps<{
  type?: 'button' | 'submit' | 'reset'
  variant?: 'primary' | 'secondary'
}>()

const variantClass =
  props.variant === 'secondary'
    ? 'bg-gray-500 text-black hover:brightness-95'
    : 'bg-[#8B0000] text-black hover:brightness-95'
</script>
