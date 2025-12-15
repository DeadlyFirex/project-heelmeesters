<template>
  <Button
    v-bind="attrs"
    @click="logout"
    class="w-auto! bg-red-600 hover:bg-red-500 px-4 py-1.5 rounded-lg transition-all duration-300 text-white font-semibold shadow-md hover:shadow-lg hover:scale-105 transform"
  >
    Log uit
  </Button>
</template>

<script setup lang="ts">
import { useAttrs } from 'vue'
import { useRouter } from 'vue-router'
import Button from './Button.vue'

const attrs = useAttrs()
const router = useRouter()

function logout() {
  console.log("clicked")
  localStorage.removeItem('user')  // Verwijder opgeslagen user
  router.push('/login')             // Redirect naar login pagina
}
</script>
