﻿<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header
    title="Huisarts"
    ></Header>

  <button
    type="button"
    @click="$router.push('/generalpractitioner/referral')"
    class="px-4 py-2 text-sm font-semibold
          bg-red-800 text-white
          rounded-full
          hover:bg-red-700
          transition-colors duration-200"
  >
    + Doorverwijzing
  </button>
  <!-- <button
    type="button"
    @click="$router.push('/generalpractitioner/patients')"
    class="px-4 py-2 text-sm font-semibold
          bg-red-800 text-white
          rounded-full
          hover:bg-red-700
          transition-colors duration-200"
  >
    + Patiënten
  </button> -->
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import Header from '@/components/Header.vue';

const router = useRouter();

</script>
