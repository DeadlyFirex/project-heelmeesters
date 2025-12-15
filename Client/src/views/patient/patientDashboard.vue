<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <HeaderBar
    title="Patiënt"
    />
    <button
      type="button"
      @click="$router.push('/patient/agenda')"
      class="px-6 py-3 text-sm font-semibold
             bg-red-600 text-white
             rounded-lg shadow-md
             hover:bg-red-500 hover:scale-105 transform
             transition-all duration-200"
    >
      Agenda Inzien
    </button>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import HeaderBar from '@/components/HeaderBar.vue';

const router = useRouter();

</script>
