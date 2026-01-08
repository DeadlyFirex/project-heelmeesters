<script setup lang="ts">
  import Button from './Button.vue';
</script>

<template>
  <Button :class="[
      'inline-block w-fit px-6 py-2 bg-white !text-black border border-black',
      'rounded-xl font-semibold transition-all hover:bg-[#7f1d1d] cursor-pointer w-fit max-w-fit',
      'hover:!text-white hover:ring-4 hover:ring-black/10'
    ]">
    Ga terug
  </Button>
</template>
