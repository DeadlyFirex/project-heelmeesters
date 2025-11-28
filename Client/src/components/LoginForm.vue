<template>
  <form novalidate @submit.prevent="onSubmit" class="space-y-6">
    <Input
      id="email"
      label="E-mail"
      type="email"
      placeholder="naam@voorbeeld.nl"
      v-model="email"
    />

    <Input
      id="password"
      label="Wachtwoord"
      type="password"
      placeholder="••••••••"
      v-model="password"
    />

    <Button type="submit" variant="primary">Inloggen</Button>

    <p class="text-center text-xs text-gray-500 mt-4">
      Problemen met inloggen? Neem contact op met de servicedesk.
    </p>
  </form>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import Input from './Input.vue'
import Button from './Button.vue'

const email = ref('')
const password = ref('')

function onSubmit() {
  // Hier API call / login logic toevoegen
  console.log('Login attempt:', { email: email.value, password: password.value })
  alert('Succesvol ingelogd (demo)')
}
</script>
