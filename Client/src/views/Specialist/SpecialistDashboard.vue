<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <HeaderBar
     title="Specialist"
    />

    <main class="flex-grow flex justify-center items-center p-4">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-8 w-full max-w-5xl mx-auto">
        <Button
          type="button"
          variant="primary"
          class="flex flex-col items-start p-6 shadow-md hover:scale-105 transform transition-all duration-200"
          @click="$router.push('/specialist/agenda')"
        >
          <h3 class="text-lg font-semibold mb-2">Agenda</h3>
          <p class="text-sm">Uw afspraken en planning</p>
        </Button>

        <Button
          type="button"
          variant="primary"
          class="flex flex-col items-start p-6 shadow-md hover:scale-105 transform transition-all duration-200"
          @click="$router.push('/specialist/dossiers')"
        >
          <h3 class="text-lg font-semibold mb-2">Dossiers</h3>
          <p class="text-sm">Inzien en beheren van cliëntengegevens</p>
        </Button>

        <Button
          type="button"
          variant="primary"
          class="flex flex-col items-start p-6 shadow-md hover:scale-105 transform transition-all duration-200"
          @click="goTo('/specialist/treatments')"
        >
          <h3 class="text-lg font-semibold mb-2">Behandelingen</h3>
          <p class="text-sm">Behandelprotocollen en voortgang</p>
        </Button>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import HeaderBar from '@/components/HeaderBar.vue';
import Button from '@/components/Buttons/Button.vue'

const router = useRouter();

const goTo = (name: string) => {
  router.push({ name: name });
};
</script>
