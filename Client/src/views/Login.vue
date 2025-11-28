<template>
  <div class="min-h-screen flex items-center justify-center px-4">
    <div class="w-full max-w-md p-10 border rounded-2xl shadow-lg border-gray-200 bg-white">
      <!-- Logo / Header -->
      <header class="flex flex-col items-center gap-4 mb-8">
        <img src="../assets/LogoHeelmeesters.png" alt="De zachte heelmeesters" class="w-32 h-auto" />
        <div class="text-xs text-gray-500 text-center">Zorgzaam • Digitaal • Deskundig</div>
      </header>

      <!-- Login form -->
      <LoginForm />
    </div>
  </div>
</template>

<script setup lang="ts">
import LoginForm from '../components/LoginForm.vue'
</script>
