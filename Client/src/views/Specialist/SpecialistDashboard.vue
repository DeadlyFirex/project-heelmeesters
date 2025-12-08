<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">

    <header class="bg-gradient-to-r from-red-800 to-red-900 text-white shadow-2xl p-6 border-b-4 border-red-800">
      
      <div class="flex items-center justify-between">
        <h1 class="text-2xl font-bold-500 tracking-wider bg-gradient-to-r from-white to-red-100 bg-clip-text text-transparent">
          Specialisten Dashboard
        </h1>
        <button class="bg-red-600 hover:bg-red-500 px-6 py-2.5 rounded-lg transition-all duration-300 text-white font-semibold shadow-lg hover:shadow-xl hover:scale-105 transform">
          Logout
        </button>
      </div>
    </header>

    <main class="flex-grow flex justify-center items-center p-4">

      <div class="grid grid-cols-1 md:grid-cols-3 gap-8 w-full max-w-5xl mx-auto">

        <button @click="goTo('Agenda')" class="clean-action-button">
          <span class="font-semibold text-3xl mb-1 text-gray-800">Agenda</span>
          <p class="mt-2 text-gray-600">Uw afspraken en planning</p>
        </button>

        <button @click="goTo('Dossiers')" class="clean-action-button">
          <span class="font-semibold text-3xl mb-1 text-gray-800">Dossiers</span>
          <p class="mt-2 text-gray-600">Inzien en beheren van cliëntengegevens</p>
        </button>

        <button @click="goTo('Behandelingen')" class="clean-action-button">
          <span class="font-semibold text-3xl mb-1 text-gray-800">Behandelingen</span>
          <p class="mt-2 text-gray-600">Behandelprotocollen en voortgang</p>
        </button>

      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';

const router = useRouter();

const goTo = (name: string) => {
  router.push({ name: name });
};
</script>

<style scoped>
.clean-action-button {
  border: 1px solid #fca5a5;
  border-radius: 0.5rem;
  padding: 2rem;
  background-color: white;
  transition: all 0.3s ease;
}

.clean-action-button:hover {
  border-color: #dc2626;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}
</style>
