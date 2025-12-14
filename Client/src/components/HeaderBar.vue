<template>
  <header class="bg-gradient-to-r from-red-800 to-red-900 text-white shadow-2xl p-6 border-b-4 border-red-800">
    <div class="flex items-center justify-between">
      <h1 class="text-2xl font-bold-500 tracking-wider bg-gradient-to-r from-white to-red-100 bg-clip-text text-transparent">
        {{ title }}
      </h1>
      <button
        class="bg-red-600 hover:bg-red-500 px-6 py-2.5 rounded-lg transition-all duration-300 text-white font-semibold shadow-lg hover:shadow-xl hover:scale-105 transform"
      >
        Logout
      </button>
    </div>
  </header>
</template>

<script setup lang="ts">
const props = defineProps<{
  title: string;
}>();
</script>
