<script setup lang="ts">
  import ButtonLogOut from './Buttons/ButtonLogOut.vue';
  import ButtonNavigation from './Buttons/ButtonNavigation.vue';

  const props = defineProps<{
    title: string
    roles?: string[]
  }>()
</script>

<template>
  <header class="bg-red-700 text-white p-4 border-b-4 border-red-800" role="banner" aria-label="Hoofdnavigatie">
    <div class="flex items-center justify-between w-full">
      <div class="flex items-center gap-6">
        <img 
          src="@/assets/logoheelmeesters.png" 
          class="h-16 w-auto object-contain"
          alt="Heelmeesters logo"
        />

        <h1 class="text-2xl font-bold bg-linear-to-r from-white to-red-100 bg-clip-text text-transparent">
            {{ title }}
        </h1>
      </div>

      <nav class="inline-flex items-center gap-4 px-4 py-2 w-fit" aria-label="Navigatie menu">
        <ButtonNavigation v-if="roles && roles.includes('PAT')"
          type="button"
          @click="$router.push('/patient/dashboard')" aria-label="Ga naar mijn dashboard">
            Dashboard
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('PAT')"
          type="button"
          @click="$router.push('/agenda')" aria-label="Ga naar mijn agenda">
          Mijn agenda
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('PAT')"
          type="button"
          @click="$router.push('/appointments/create')" aria-label="Ga naar da afspraakaanmaak pagina">
            Afspraak maken
        </ButtonNavigation>
      </nav>

      <ButtonLogOut aria-label="Uitloggen">Log uit</ButtonLogOut>
    </div>
  </header>
</template>