<template>
  <div class="min-h-screen flex items-center justify-center px-4">
    <div class="w-full max-w-2xl p-10 bg-white rounded-3xl shadow-xl flex flex-col md:flex-row overflow-hidden">

      <!-- Left: Logo / info -->
      <div class="hidden md:flex flex-col items-center justify-center bg-red-900 text-white p-10 md:w-1/2 rounded-l-3xl">
        <router-link to="/">
          <img src="@/assets/logoheelmeesters.png" alt="De zachte heelmeesters" class="w-32 h-auto mb-6"/>
        </router-link>
        <h2 class="text-3xl font-bold mb-2">Welkom bij Heelmeesters</h2>
        <p class="text-sm text-gray-100 text-center">Zorgzaam • Digitaal • Deskundig</p>
      </div>

      <!-- Right: Registration form -->
      <div class="w-full md:w-1/2">
        <RegisterForm />
      </div>

    </div>
  </div>
</template>


<script setup lang="ts">
import RegisterForm from '../components/RegisterForm.vue'
</script>
