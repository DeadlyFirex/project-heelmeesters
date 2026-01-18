<template>
  <Button v-bind="attrs" type="button">
    <slot />
  </Button>
</template>

<script setup lang="ts">
import { useAttrs } from 'vue'
import Button from './Button.vue'

const attrs = useAttrs()
</script>
