<template>
  <div class="min-h-screen flex flex-col items-center justify-center bg-gradient-to-b from-red-100 via-white to-red-50 px-4">
    <!-- Logo -->
    <img src="@/assets/logoheelmeesters.png" alt="De Zachte Heelmeesters" class="h-32 mb-6" />

    <!-- Titel -->
    <h1 class="text-5xl font-extrabold text-red-900 mb-4 text-center drop-shadow-md">
      De Zachte Heelmeesters
    </h1>

    <!-- Korte tekst -->
    <p class="text-center text-gray-700 mb-10 max-w-lg">
      Uw digitale portaal voor zorg en administratie. Log in of registreer om toegang te krijgen tot uw persoonlijke dashboard.
    </p>

    <!-- Knoppen in card -->
    <div class="flex flex-col md:flex-row gap-6 bg-white p-8 rounded-xl shadow-xl">
      <button
        type="button"
        @click="$router.push('/login')"
        class="px-8 py-4 bg-red-900 text-white font-semibold rounded-lg shadow-lg hover:bg-red-800 transform hover:-translate-y-1 transition"
      >
        Inloggen
      </button>

      <button
        type="button"
        @click="$router.push('/register')"
        class="px-8 py-4 bg-white border border-red-900 text-red-900 font-semibold rounded-lg shadow-lg hover:bg-red-100 transform hover:-translate-y-1 transition"
      >
        Registreren
      </button>
    </div>

    <!-- Footer -->
    <p class="mt-12 text-gray-500 text-sm">
      &copy; 2025 De Zachte Heelmeesters. Alle rechten voorbehouden.
    </p>
  </div>
</template>

<script setup lang="ts">
// Geen extra logica nodig
</script>
