<template>
  <div class="p-6 md:p-10">
    <!-- General Error Message -->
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
        <InputField
          id="firstName"
          v-model="form.firstName"
          label="Voornaam"
          type="text"
          :error="errors.firstName"
        />
        <InputField
          id="lastName"
          v-model="form.lastName"
          label="Achternaam"
          type="text"
          :error="errors.lastName"
        />
      </div>

      <!-- Email & Password -->
      <InputField
        id="email"
        v-model="form.email"
        label="E-mail"
        type="email"
        :error="errors.email"
      />
      <InputField
        id="password"
        v-model="form.password"
        label="Wachtwoord"
        type="password"
        :error="errors.password"
      />
      <InputField
        id="confirm_password"
        v-model="form.confirm_password"
        label="Wachtwoord Bevestigen"
        type="password"
        :error="errors.confirm_password"
      />

      <!-- Patiënt Specifiek -->
      <div v-if="role === 'Patiënt'">
        <InputField
          id="dob"
          v-model="form.dateOfBirth"
          label="Geboortedatum"
          type="date"
          :error="errors.dateOfBirth"
        />

        <!-- Huisarts -->
        <div>
          <label class="block text-sm mb-1 font-medium">Kies huisarts</label>
          <select v-model="selectedDoctor"
                  :class="['w-full px-4 py-3 rounded-lg border', errors.doctor ? 'border-red-600' : 'border-gray-300']">
            <option disabled value="">Selecteer</option>
            <option v-for="doc in doctors" :key="doc.id" :value="doc.id">
              {{ doc.firstName }} {{ doc.lastName }}
            </option>
          </select>
          <p v-if="errors.doctor" class="text-red-600 text-sm mt-1">{{ errors.doctor }}</p>
        </div>

        <!-- Verzekeraar -->
        <div class="mt-4">
          <label class="block text-sm mb-1 font-medium">Kies verzekeraar</label>
          <select v-model="selectedInsurer"
                  :class="['w-full px-4 py-3 rounded-lg border', errors.insurer ? 'border-red-600' : 'border-gray-300']">
            <option disabled value="">Selecteer</option>
            <option v-for="ins in insurers" :key="ins.id" :value="ins.id">
              {{ ins.name }}
            </option>
          </select>
          <p v-if="errors.insurer" class="text-red-600 text-sm mt-1">{{ errors.insurer }}</p>
        </div>
      </div>

      <!-- Gender -->
      <div>
        <label class="block text-sm mb-1 font-medium">Geslacht</label>
        <select
          v-model="form.gender"
          :class="['w-full px-4 py-3 rounded-lg border focus:outline-none focus:ring-2 focus:ring-red-900', errors.gender ? 'border-red-600' : 'border-gray-300']">
          <option disabled value="">Selecteer</option>
          <option>Man</option>
          <option>Vrouw</option>
          <option>Anders</option>
        </select>
        <p v-if="errors.gender" class="text-red-600 text-sm mt-1" data-testid="gender-error">{{ errors.gender }}</p>
      </div>

      <!-- Medewerker: only BIG number -->
      <div v-if="role !== 'Patiënt'">
        <InputField
          id="big"
          v-model="form.bigNumber"
          label="BIG Nummer"
          type="text"
          placeholder="12345678901"
          :error="errors.bigNumber"
        />
      </div>

      <!-- Submit -->
      <Button
        type="submit"
        class="w-full py-3 mt-4 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors"
      >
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

const { form, role, loading, register, roles, errorMessage, errors, doctors, selectedDoctor, insurers, selectedInsurer } = useRegister()
</script>

<style>
  .error {
  border-color: red;
}

.error-icon {
  color: red;
  margin-left: 4px;
}

.error-text {
  color: red;
  font-size: 0.875rem;
  margin-top: 2px;
}

</style>
