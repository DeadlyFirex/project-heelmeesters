<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Administratie">

      <ButtonNavigation type="button"
                        @click="$router.push('/administrative/declarations')">
        Declaraties
      </ButtonNavigation>
    </Header>

    <main class="p-6">
      <h2 class="text-xl font-semibold mb-2">
        Welkom bij het administratiedashboard
      </h2>
      <p class="text-gray-600">
        Hier kun je ingediende declaraties bekijken en verwerken.
      </p>
    </main>
  </div>
</template>

<script setup lang="ts">
  import { useRouter } from 'vue-router';
  import Header from '@/components/Header.vue';
  import ButtonNavigation from '@//components/Buttons/ButtonNavigation.vue'

  const router = useRouter();

</script>
