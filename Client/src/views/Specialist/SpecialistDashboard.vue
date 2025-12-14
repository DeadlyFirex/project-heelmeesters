<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <HeaderBar />

    <main class="flex-grow flex justify-center items-center p-4">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-8 w-full max-w-5xl mx-auto">
        <ActionTile
          title="Agenda"
          description="Uw afspraken en planning"
          routeName="Agenda"
          @click-action="goTo"
        />
        <ActionTile
          title="Dossiers"
          description="Inzien en beheren van cliëntengegevens"
          routeName="Dossiers"
          @click-action="goTo"
        />
        <ActionTile
          title="Behandelingen"
          description="Behandelprotocollen en voortgang"
          routeName="Behandelingen"
          @click-action="goTo"
        />
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import HeaderBar from '@/components/HeaderBar.vue';
import ActionTile from '@/components/ActionTile.vue';

const router = useRouter();

const goTo = (name: string) => {
  router.push({ name: name });
};
</script>