<script lang="ts" setup>
import { useRouter } from 'vue-router'

import Header from '@/components/Header.vue';
import Button from '@/components/Buttons/Button.vue';

const user = JSON.parse(localStorage.getItem("user") ?? "[]")
const router = useRouter()
</script>

<template>
  <Header title="Patiënt" :roles="user.roles"></Header>

  <main>
    <div class="w-full flex items-center justify-center pt-50">
      <div class="flex flex-col items-center gap-6 bg-white p-10 rounded-2xl shadow-lg w-1/3">
        <div class="w-16 h-16 flex items-center justify-center rounded-full bg-green-100">
          <span class="text-3xl text-green-600">✓</span>
        </div>

        <h1 class="text-2xl font-extrabold text-green-800 text-center"> Afspraak succesvol afgerond </h1>

        <p class="text-gray-600 text-center max-w-sm"> Uw afspraak is bevestigd en staat nu in uw agenda. </p>

        <Button
          @click="router.push('/patient/dashboard')"
          class="mt-4 px-10 py-3 bg-green-600 text-white font-bold rounded-xl hover:bg-green-700 transition-colors">
            Terug naar dashboard
        </Button>
      </div>
    </div>
  </main>
</template>
