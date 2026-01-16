<script setup lang="ts">
  import ButtonLogOut from './Buttons/ButtonLogOut.vue';
  import ButtonNavigation from './Buttons/ButtonNavigation.vue';
  import router from '@/router';

  const user = JSON.parse(localStorage.getItem("user") ?? "[]")

  const props = defineProps<{
    title: string
    roles?: string[]
  }>()

  function redirectByRole(roles: string[]) {
    if (roles.includes('SPEC')) {
      router.push('/specialist/dashboard')
    } else if (roles.includes('GP')) {
      router.push('/generalpractitioner/dashboard')
    } else if (roles.includes('PAT')) {
      router.push('/patient/dashboard')
    } else {
      router.push('/dashboard')
    }
  }
</script>

<template>
  <header class="bg-red-700 text-white p-4 border-b-4 border-red-800" role="banner" aria-label="Hoofdnavigatie">
    <div class="flex items-center justify-between w-full">
      <div class="flex items-center gap-6">
        <img
          src="/logoheelmeesters.png"
          class="h-16 w-auto object-contain"
          alt="Heelmeesters logo"
        />

        <h1 class="text-2xl font-bold bg-linear-to-r from-white to-red-100 bg-clip-text text-transparent">
            {{ title }}
        </h1>
      </div>

      <nav class="inline-flex items-center gap-4 px-4 py-2 w-fit" aria-label="Navigatie menu">
        <!-- Dashboard -->
        <ButtonNavigation v-if="roles && (roles.includes('PAT') || roles.includes('SPEC') || roles.includes('GP'))"
          type="button"
          @click="redirectByRole(user.roles)" aria-label="Ga naar mijn dashboard">
            Dashboard
        </ButtonNavigation>

        <!-- Agenda -->
        <ButtonNavigation v-if="roles && (roles.includes('PAT') || roles.includes('SPEC'))"
          type="button"
          @click="$router.push('/agenda')" aria-label="Ga naar mijn agenda">
            Mijn agenda
        </ButtonNavigation>

        <!-- Patiënts -->
        <ButtonNavigation v-if="roles && roles.includes('PAT')"
          type="button"
          @click="$router.push('/appointments/create')" aria-label="Ga naar de afspraakaanmaak pagina">
            Afspraak maken
        </ButtonNavigation>

        <!-- Medical Records -->
        <ButtonNavigation v-if="roles && roles.includes('PAT')"
          type="button"
          @click="$router.push('/medicalrecord')" aria-label="Ga naar de patiënten dossiers">
            Medisch Dossier
        </ButtonNavigation>

        <!-- General practitioners -->
        <ButtonNavigation v-if="roles && roles.includes('GP')"
          type="button"
          @click="$router.push('/generalpractitioner/referral')" aria-label="Ga naar de doorverwijzingaanmaak pagina">
            Doorverwijzingen
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('GP')"
          type="button"
          @click="$router.push('/generalpractitioner/patients')" aria-label="Ga naar de patiëntenoverzicht pagina">
            Patiënten
        </ButtonNavigation>

        <!-- Specialists -->
        <ButtonNavigation v-if="roles && roles.includes('SPEC')"
          type="button"
          @click="$router.push('/specialist/dossiers')" aria-label="Ga naar de patiënten dossiers">
            Dossiërs
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('SPEC')"
          type="button"
          @click="$router.push('/specialist/treatments')" aria-label="Ga naar de behandelingen">
            Behandelingen
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('SPEC') || roles?.includes('GP')"
          type="button"
          @click="$router.push('/medicalrecord/create')" aria-label="Ga naar het aanmaken van een medisch dossier">
            Medisch dossier aanvullen
        </ButtonNavigation>
      </nav>

      <ButtonLogOut aria-label="Uitloggen">Log uit</ButtonLogOut>
    </div>
  </header>
</template>
