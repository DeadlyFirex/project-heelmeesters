<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header v-if="user "title="Admin" :roles="user.roles ?? []"/>

    <main class="p-6">
      <h2 class="text-xl font-semibold mb-2">
        Welkom bij het systeembeheerder dashboard
      </h2>
      <p class="text-gray-600">
        Op deze pagina is het mogelijk om systeeminformatie en auditlogboeken inzien.
      </p>
    </main>
  </div>
</template>

<script setup lang="ts">
  import { useRouter } from 'vue-router'
  import Header from '@/components/Header.vue'
  import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue'
  import { useAudit } from '@/components/composeables/UseAudit'

  const router = useRouter()
  const user = JSON.parse(localStorage.getItem("user") ?? "{}")
</script>
