<script lang="ts" setup>
import Header from '@/components/Header.vue';
import Button from '@/components/Buttons/Button.vue';
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue';
import { useRouter } from 'vue-router'

const router = useRouter()

</script>

<template>
  <Header title="Patiënt">
    <ButtonNavigation
      type="button"
      @click="$router.push('/patient/dashboard')">
        Dashboard
    </ButtonNavigation>

    <ButtonNavigation
      type="button"
      @click="$router.push('/patient/agenda')">
        Mijn agenda
    </ButtonNavigation>

    <ButtonNavigation
      type="button"
      @click="$router.push('/appointments/create')">
        Afspraak maken
    </ButtonNavigation>
  </Header>

  <main class="min-h-screen flex items-center justify-center bg-gray-50">
  <div class="flex flex-col items-center gap-6 bg-white p-10 rounded-2xl shadow-lg">

    <!-- Check icon -->
    <div class="w-16 h-16 flex items-center justify-center rounded-full bg-green-100">
      <span class="text-3xl text-green-600">✓</span>
    </div>

    <h1 class="text-2xl font-extrabold text-green-800 text-center">
      Afspraak succesvol afgerond
    </h1>

    <p class="text-gray-600 text-center max-w-sm">
      Uw afspraak is bevestigd en staat nu in uw agenda.
    </p>

    <Button
      @click="router.push('/patient/dashboard')"
      class="mt-4 px-10 py-3 bg-green-600 text-white font-bold rounded-xl hover:bg-green-700 transition-colors"
    >
      Terug naar dashboard
    </Button>

  </div>
</main>
</template>
