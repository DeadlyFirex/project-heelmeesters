<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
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
  </div>
</template>

<script setup lang="ts">
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue';
import Header from '@/components/Header.vue';
</script>
