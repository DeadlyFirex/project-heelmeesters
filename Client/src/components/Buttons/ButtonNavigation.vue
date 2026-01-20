<template>
  <Button v-bind="attrs"
          type="button"
          :class="[
      'inline-block !w-fit font-semibold text-center !cursor-pointer transition-all duration-200 border rounded-xl',
      attrs.class ? attrs.class : 'px-8 py-3 mt-5 bg-white !text-black border-black hover:bg-[#7f1d1d] hover:!text-white hover:border-[#7f1d1d] hover:ring-4 hover:ring-black/20'
    ]">
    <slot></slot>
  </Button>
</template>

<script setup lang="ts">
  import { useAttrs } from 'vue'
  import Button from './Button.vue'

  const attrs = useAttrs()
</script>
