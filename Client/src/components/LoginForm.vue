<template>
  <div class="p-6 md:p-10 max-w-md mx-auto">

    <h2 class="text-2xl font-bold mb-6 text-center">Inloggen</h2>

        <!-- Error Message -->
    <div
      v-if="errorMessage"
      class="bg-red-100 border border-red-300 text-red-800 px-4 py-3 rounded-lg mb-4"
    >
      {{ errorMessage }}
    </div>

    <form @submit.prevent="login" class="space-y-4">

      <!-- Email -->
      <InputField id="email" v-model="form.email" label="E-mail" type="email" placeholder="naam@voorbeeld.nl" />

      <!-- Password -->
      <InputField id="password" v-model="form.password" label="Wachtwoord" type="password" placeholder="••••••••" />


      <!-- Submit -->
      <Button type="submit" class="w-full py-3 mt-4 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors">
        Inloggen
      </Button>

      <!-- Optional: forgot password / register links -->
      <div class="flex justify-between mt-2 text-sm text-gray-500">
        <a href="/register" class="hover:underline">Registreren</a>
      </div>
    </form>
  </div>
</template>

<script setup lang="ts">
import InputField from '../components/Inputs/Input.vue'
import Button from '../components/Buttons/Button.vue'
import { useLogin } from '../components/composeables/UseLogin'

const { form, login, errorMessage } = useLogin()
</script>
