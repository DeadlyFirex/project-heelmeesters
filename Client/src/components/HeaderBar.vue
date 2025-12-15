<template>
  <header class="bg-gradient-to-r from-red-800 to-red-900 text-white shadow-xl border-b border-red-700">
    <div class="max-w-7xl mx-auto px-6 py-4 flex items-center justify-between">

      <!-- Title -->
      <h1 class="text-2xl font-semibold tracking-wide">
        {{ title }}
      </h1>

              <!-- Button voor patiënten --

      <!-- Actions -->
      <div class="flex items-center gap-4">
        <LogOutButton
          class="px-5 py-2 text-sm font-semibold
                 bg-red-600
                 rounded-lg
                 hover:bg-red-500
                 transition-colors duration-200"
        >
          Logout
        </LogOutButton>

      </div>
    </div>
  </header>
</template>

<script setup lang="ts">

  import { computed } from 'vue'
import { useRoute } from 'vue-router'
import LogOutButton from '../components/Buttons/ButtonLogOut.vue'
const route = useRoute()

const user = JSON.parse(localStorage.getItem('user') || '{}')
console.log(user)
// Rol checks
//const isGp = computed(() => user?.roles?.includes('GP') ?? false)
//const isPatient = computed(() => user?.roles?.includes('PAT') ?? false)
//const isOnAgendaPage = computed(() => route.path === '/patient/agenda')

//const isOnReferralPage = computed(() => route.path === '/generalpractitioner/referral')


const props = defineProps<{
  title: string;
}>();


</script>
