<script lang="ts" setup>
import Header from '@/components/Header.vue';
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue';
import { useRouter } from 'vue-router'

const router = useRouter()

const goToDashboard = () => {
  router.push('/patient/dashboard')
}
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
  <div class="flex flex-col items-center justify-center h-1/2">
    <h1 class="text-2xl font-bold text-green-800 mb-4">
      Afspraak is succesvol afgerond
    </h1>
    <button
      @click="goToDashboard"
      class="px-8 py-2 bg-green-600 text-white rounded hover:bg-green-700 transition"
    >
      Ga naar dashboard
    </button>
  </div>
</template>
