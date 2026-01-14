﻿<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Huisarts" :roles="user.roles"></Header>
  </div>
</template>

<script setup lang="ts">
  import Header from '@/components/Header.vue';

  const user = JSON.parse(localStorage.getItem("user") ?? "[]")
</script>
