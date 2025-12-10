﻿<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <HeaderBar
      title="Make Referal"
    />

    <main class="flex-grow flex justify-center items-center p-4">
    </main>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import HeaderBar from '@/components/HeaderBar.vue';

const router = useRouter();

const goTo = (name: string) => {
  router.push({ name: name });
};
</script>
