<template>
  <div class="p-6 md:p-10">
    <!-- Error Message -->
    <div
      v-if="errorMessage"
      class="bg-red-100 border border-red-300 text-red-800 px-4 py-3 rounded-lg mb-4"
    >
      {{ errorMessage }}
    </div>

    <!-- Role Selector -->
    <div class="flex gap-2 mb-6 justify-center flex-wrap">
      <button
        v-for="r in roles"
        :key="r"
        @click="role = r"
        type="button"
        :class="[
          'px-4 py-2 rounded-full font-semibold transition-colors',
          role === r ? 'bg-red-900 text-white' : 'bg-gray-200 text-gray-700 hover:bg-gray-300'
        ]"
      >
        {{ r }}
      </button>
    </div>

    <!-- Registration Form -->
    <form @submit.prevent="register" class="space-y-4">

      <!-- First + Last Name in one row -->
      <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
        <InputField id="firstName" v-model="form.firstName" label="Voornaam" type="text" />
        <InputField id="lastName" v-model="form.lastName" label="Achternaam" type="text" />
      </div>

      <!-- Email & Password -->
      <InputField id="email" v-model="form.email" label="E-mail" type="email" />
      <InputField id="password" v-model="form.password" label="Wachtwoord" type="password" />
      <InputField id="confirm_password" v-model="form.confirm_password" label="Wachtwoord Bevestigen" type="password" />

      <!-- Patiënt Specifiek -->
      <div v-if="role === 'Patiënt'">
        <InputField id="dob" v-model="form.dateOfBirth" label="Geboortedatum" type="date" />

        <!-- Huisarts -->
        <div>
          <label class="block text-sm mb-1 font-medium">Kies huisarts</label>
          <select v-model="selectedDoctor" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
            <option disabled value="">Selecteer</option>
              <option v-for="doc in doctors" :key="doc.id" :value="doc.id">
                {{ doc.firstName }} {{ doc.lastName }}
              </option>
          </select>
        </div>

        <!-- Verzekeraar -->
        <div class="mt-4">
          <label class="block text-sm mb-1 font-medium">Kies verzekeraar</label>
          <select v-model="selectedInsurer" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
            <option disabled value="">Selecteer</option>
            <option v-for="ins in insurers" :key="ins.id" :value="ins.id">
              {{ ins.name }}
            </option>
          </select>
        </div>
      </div>

      <!-- Gender -->
      <div>
        <label class="block text-sm mb-1 font-medium">Geslacht</label>
        <select v-model="form.gender" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
          <option disabled value="">Selecteer</option>
          <option>Man</option>
          <option>Vrouw</option>
          <option>Anders</option>
        </select>
      </div>

      <!-- Medewerker: only BIG number -->
      <div v-if="role !== 'Patiënt'">
        <InputField id="big" v-model="form.bigNumber" label="BIG Nummer" type="text" placeholder="12345678901" />
      </div>

      <!-- Submit -->
      <Button type="submit" class="w-full py-3 mt-4 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors">
        Registreren
      </Button>
    </form>

    <!-- Login Link -->
    <div class="flex justify-center mt-2 text-sm text-gray-500">
      <a href="/login" class="hover:underline">Heb je al een account?</a>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRegister } from '../components/composeables/UseRegister'
import InputField from '../components/Inputs/Input.vue'
import Button from '../components/Buttons/Button.vue'

const { form, role, loading, register, roles, errorMessage, doctors, selectedDoctor, insurers, selectedInsurer } = useRegister()
</script>
