<script setup lang="ts">
  import ButtonLogOut from './Buttons/ButtonLogOut.vue';
  import ButtonNavigation from './Buttons/ButtonNavigation.vue';
  import { useRoute } from 'vue-router'

  const route = useRoute()

  const props = defineProps<{
    title: string
    roles?: string[]
  }>()
</script>

<template>
  <header class="bg-red-700 text-white p-4 border-b-4 border-red-800">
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

      <nav class="inline-flex items-center gap-4 px-4 py-2 w-fit">
        <ButtonNavigation v-if="roles && roles.includes('PAT') && route.path !== '/patient/dashboard'"
          type="button"
          @click="$router.push('/patient/dashboard')">
            Dashboard
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('PAT') && route.path !== '/patient/agenda'"
          type="button"
          @click="$router.push('/patient/agenda')">
          Mijn agenda
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('ADM') && route.path !== '/admin/audittrails'"
          type="button"
          @click="$router.push('/admin/audittrails')">
            AuditTrails inzien
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('ADM') && route.path !== '/admin/manageroles'"
          type="button"
          @click="$router.push('/admin/manageroles')">
            Rollen Beheren
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('ADM') && route.path !== '/admin/employeemanage'"
          type="button"
          @click="$router.push('/admin/employeemanage')">
            Personeel Beheren
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('ADM') && route.path !== '/admin/massimport'"
          type="button"
          @click="$router.push('/admin/massimport')">
            Personeelslijst Importeren
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('ADM') && route.path !== '/admin/anonymize'"
          type="button"
          @click="$router.push('/admin/anonymize')">
            Patienten Anonimiseren
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('PAT') && route.path !== '/appointments/creates'"
          type="button"
          @click="$router.push('/appointments/create')">
            Afspraak maken
        </ButtonNavigation>
      </nav>

      <ButtonLogOut>Log uit</ButtonLogOut>
    </div>
  </header>
</template>
