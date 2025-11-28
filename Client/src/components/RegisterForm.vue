<template>
  <div class="min-h-screen flex items-center justify-center bg-gray-50 p-4">
    <div class="w-full max-w-lg p-8 bg-white rounded-2xl shadow-md">

      <!-- Role selector -->
      <div class="flex gap-2 mb-6 justify-center">
        <button
          v-for="r in roles"
          :key="r"
          @click="role = r"
          type="button"
          :class="['px-4 py-2 rounded-full font-semibold', role === r ? 'bg-red-900 text-white' : 'bg-gray-200']"
        >
          {{ r }}
        </button>
      </div>

      <!-- Dynamic form -->
      <form @submit.prevent="onSubmit" class="space-y-4">

        <!-- Common fields -->
        <InputField id="email" v-model="form.email" label="E-mail" type="email" placeholder="naam@voorbeeld.nl" />
        <InputField id="password" v-model="form.password" label="Wachtwoord" type="password" placeholder="••••••••" />
        <InputField id="dob" v-model="form.dob" label="Geboortedatum" type="date" />

        <div>
          <label class="block text-sm mb-1">Geslacht</label>
          <select v-model="form.gender" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
            <option disabled value="">Selecteer</option>
            <option>Man</option>
            <option>Vrouw</option>
            <option>Anders</option>
          </select>
        </div>

        <!-- Role-specific fields -->
        <div v-if="role === 'Specialist'">
          <InputField id="big-specialist" v-model="form.bigNumber" label="BIG Nummer" type="text" placeholder="12345678901" />
          <div>
            <label class="block text-sm mb-1">Specialismen</label>
            <select v-model="form.specialisms" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
              <option v-for="s in specialismOptions" :key="s">{{ s }}</option>
            </select>
          </div>
        </div>

        <div v-if="role === 'Huisarts'">
          <InputField id="big-huisarts" v-model="form.bigNumber" label="BIG Nummer" type="text" placeholder="12345678901" />
        </div>

        <div v-if="role === 'Planner'">
          <InputField id="agenda" v-model="form.agenda" label="Agenda" type="text" placeholder="Bijv. koppel Google Calendar" />
        </div>

        <Button type="submit">Registreren</Button>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import InputField from '../components/Input.vue'
import Button from '../components/Button.vue'

const roles = ['Patient', 'Specialist', 'Huisarts', 'Planner']
const role = ref('Patient')

const specialismOptions = ['Cardiologie', 'Dermatologie', 'Orthopedie', 'Psychiatrie']

const form = reactive({
  email: '',
  password: '',
  dob: '',
  gender: '',
  bigNumber: '',
  specialisms: [] as string[],
  agenda: ''
})

function onSubmit() {
  console.log('Form submitted', role.value, form)
  alert(`Registratie voor ${role.value} succesvol (demo)`)
  // Hier kun je een echte API-call toevoegen
}
</script>
