<template>
  <Button
    v-bind="attrs"
    type="button"
    class="!w-fit !p-3 !bg-white !text-black !border !border-black"
  >
    <slot></slot>
  </Button>
</template>

<script setup lang="ts">
import { useAttrs } from 'vue'
import Button from './Button.vue'

const attrs = useAttrs()
</script>
