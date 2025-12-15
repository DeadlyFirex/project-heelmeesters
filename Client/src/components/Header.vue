<script setup lang="ts">
import ButtonLogOut from './Buttons/ButtonLogOut.vue';
const props = defineProps<{
  title: String
}>()
</script>

<template>
  <header class="bg-red-700 text-white p-4 border-b-4 border-red-800">
    <div class="flex items-center justify-between w-full">
      <div class="flex items-center gap-6">
        <img 
          src="@/assets/logoheelmeesters.png" 
          class="h-16 w-auto object-contain"
          alt="Heelmeesters logo"
        />
        <h1 class="text-2xl font-bold bg-linear-to-r from-white to-red-100 bg-clip-text text-transparent">
            {{ title }}
        </h1>
      </div>
      <nav class="inline-flex items-center gap-4 px-4 py-2 w-fit">
        <slot></slot>
      </nav>
      <ButtonLogOut>Log uit</ButtonLogOut>
    </div>
  </header>
</template>