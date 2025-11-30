<template>
  <div class="p-6 md:p-10">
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
    <form @submit.prevent="onSubmit" class="space-y-4">

      <!-- Email & Password -->
      <InputField id="email" v-model="form.email" label="E-mail" type="email" placeholder="naam@voorbeeld.nl" />
      <InputField id="password" v-model="form.password" label="Wachtwoord" type="password" placeholder="••••••••" />
      <InputField id="confirm_password" v-model="form.confirm_password" label="Wachtwoord Bevestigen" type="confirm_password" placeholder="••••••••" />
      <InputField id="dob" v-model="form.dob" label="Geboortedatum" type="date" />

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

      <!-- Role-specific fields -->
      <div v-if="role === 'Specialist'">
        <InputField id="big-specialist" v-model="form.bigNumber" label="BIG Nummer" type="text" placeholder="12345678901" />
        <div>
          <label class="block text-sm mb-1 font-medium">Specialismen</label>
          <select v-model="form.specialisms" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
            <option v-for="s in specialismOptions" :key="s">{{ s }}</option>
          </select>
        </div>
      </div>

      <div v-if="role === 'Patient'">
        <label class="block text-sm mb-1 font-medium">Kies je huisarts</label>
        <select v-model="form.selectedHuisarts" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
          <option disabled value="">Selecteer een huisarts</option>
          <option v-for="h in huisartsen" :key="h.id" :value="h.id">
            {{ h.name }}
          </option>
        </select>
      </div>

      <div v-if="role === 'Huisarts'">
        <InputField id="big-huisarts" v-model="form.bigNumber" label="BIG Nummer" type="text" placeholder="12345678901" />
      </div>

      <div v-if="role === 'Planner'">
        <InputField id="agenda" v-model="form.agenda" label="Agenda" type="text" placeholder="Bijv. koppel Google Calendar" />
      </div>
      <div class="flex justify-between mt-2 text-sm text-gray-500">
        <a href="/login" class="hover:underline">Heb je al een account?</a>
      </div>
      <!-- Submit -->
      <Button type="submit" class="w-full py-3 mt-4 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors">Registreren</Button>
    </form>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import InputField from '../components/Input.vue'
import Button from '../components/Button.vue'

const roles = ['Patient', 'Specialist', 'Huisarts', 'Planner']
const role = ref('Patient')

const specialismOptions = ['Cardiologie', 'Dermatologie', 'Orthopedie', 'Psychiatrie']

// Dummy lijst van huisartsen
const huisartsen = [
  { id: 1, name: 'Dr. Jan Jansen' },
  { id: 2, name: 'Dr. Maria de Vries' },
  { id: 3, name: 'Dr. Peter van den Berg' },
]

const form = reactive({
  email: '',
  password: '',
  confirm_password: '',
  dob: '',
  gender: '',
  bigNumber: '',
  specialisms: [] as string[],
  agenda: '',
  selectedHuisarts: null as number | null
})

function onSubmit() {
  console.log('Form submitted', role.value, form)
  alert(`Registratie voor ${role.value} succesvol (demo)`)
}
</script>
