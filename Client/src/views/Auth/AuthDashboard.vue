<template>
  <div class="p-6 md:p-10 max-w-3xl mx-auto">
    <h1 class="text-3xl font-bold mb-4">Welkom op je dashboard</h1>

    <div v-if="user">
      <p v-if="user.firstName"><strong>Voornaam:</strong> {{ user.firstName }}</p>
      <p v-if="user.lastName"><strong>Achternaam:</strong> {{ user.lastName }}</p>
      <p v-if="user.email"><strong>E-mail:</strong> {{ user.email }}</p>
      <p v-if="user.dateOfBirth"><strong>Geboortedatum:</strong> {{ user.dateOfBirth }}</p>
      <p v-if="user.gender"><strong>Geslacht:</strong> {{ user.gender }}</p>

      <!-- Alleen tonen als medewerker -->
      <p v-if="user.bigNumber"><strong>BIG-nummer:</strong> {{ user.bigNumber }}</p>

      <p v-if="user.roles"><strong>Rollen:</strong> {{ user.roles?.join(', ') }}</p>
    </div>

    <div v-else>
      <p>Geen ingelogde gebruiker gevonden. Log eerst in.</p>
    </div>

    <button @click="goToDeclarations"
            class="px-4 py-2 bg-red-900 text-white rounded hover:bg-red-800 transition-colors text-sm marginButton">
      Bekijk declaraties
    </button>

    <button @click="logout"
            class="mt-6 px-4 py-2 bg-red-900 text-white rounded hover:bg-red-800 transition-colors marginButton">
      Uitloggen
    </button>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'

interface User {
  id: string
  firstName: string
  lastName: string
  email: string
  dateOfBirth: string
  gender: string
  bigNumber?: string
  roles?: string[]
  token: string
}

const router = useRouter()
const user = ref<User | null>(null)

onMounted(() => {
  const storedUser = localStorage.getItem('user')
  if (storedUser) {
    user.value = JSON.parse(storedUser)
  } else {
    router.push('/login')
  }
})

function logout() {
  localStorage.removeItem('user')
  router.push('/login')
}

function goToDeclarations() {
  router.push({ name: 'declarations' }) // route uit je router/index.ts
}
</script>
