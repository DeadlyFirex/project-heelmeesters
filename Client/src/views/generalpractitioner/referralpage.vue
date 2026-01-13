<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">

    <Header title="Huisarts" :roles="user.roles"></Header>

    <main class="grow flex justify-center items-center p-4">

    <div class="relative w-full max-w-4xl bg-white rounded-3xl shadow-xl flex flex-col md:flex-row justify-center overflow-hidden mx-auto">
      <button
        type="button"
        @click="$router.push('/generalpractitioner/dashboard')"
        class="absolute top-6 left-6
              px-4 py-2
              bg-red-800 text-white text-sm font-semibold
              rounded-full shadow-md
              hover:bg-red-900 hover:shadow-lg
              transition-all duration-200
              focus:outline-none focus:ring-2 focus:ring-red-900 focus:ring-offset-2"
      >
        ← Dashboard
      </button>
        <div class="w-full md:w-1/2 p-8 md:p-12 mx-auto text-black">

          <h3 class="text-2xl font-bold mb-6">Gegevens invullen</h3>
          <form class="space-y-5" @submit.prevent="submitReferral">

            <div>
              <label class="block text-sm mb-1 font-medium">Kies patiënt</label>
              <select v-model="selectedPatient" :disabled="loading" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
                <option disabled value="">Selecteer een patiënt</option>
                <option v-if="loading">Patiënten laden...</option>
                <option v-for="p in patients" :key="p.id" :value="p.id">
                  {{ p.name }}
                </option>
              </select>
              <p v-if="errorMessage" class="text-sm text-red-600 mt-2">{{ errorMessage }}</p>
            </div>

            <div>
              <label class="block text-sm mb-1 font-medium">Kies specialisme</label>
              <select v-model="selectedSpecialism" :disabled="loading" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
                <option disabled value="">Selecteer een specialisme</option>
                <option v-if="loading">Specialismen laden...</option>
                <option v-for="s in specialisms" :key="s.id" :value="s.id">
                  {{ s.name }}
                </option>
              </select>
            </div>

            <div>
              <label class="block text-sm mb-1 font-medium">Kies behandeling</label>
              <select v-model="selectedTreatment" :disabled="loadingTreatments || !treatments.length" class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900">
                <option :value="null" disabled>Selecteer een behandeling</option>
                <option v-if="loadingTreatments">Behandelingen laden...</option>
                <option v-for="t in treatments" :key="t.id" :value="t.id">
                  {{ t.name }}
                </option>
              </select>
            </div>

            <div>
              <label for="referralReason" class="block text-sm mb-1 font-medium">Reden van verwijzing</label>
              <textarea id="referralReason"
                        v-model="referralReason"
                        rows="4"
                        placeholder="Omschrijf de klachten en de reden voor deze verwijzing..."
                        :disabled="loading"
                        class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-red-900 resize-none"></textarea>
            </div>
            <div>
              <button type="submit"
                      :disabled="!isFormValid || isSubmitting"
                      class="w-full py-3 px-4 mt-4 bg-red-800 text-white font-semibold rounded-lg hover:bg-red-900 transition duration-150 ease-in-out disabled:opacity-50">
                {{ isSubmitting ? 'Bezig met verzenden...' : 'Verzenden' }}
              </button>

              <p v-if="submitMessage"
                 :class="{
                    'text-green-600': submitMessage.includes('succesvol'),
                    'text-red-600': !submitMessage.includes('succesvol')
                 }"
                 class="text-sm mt-3 font-medium">
                {{ submitMessage }}
              </p>
            </div>
          </form>
        </div>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
  import { useReferral } from '../../components/composeables/useReferral.ts';
  import Header from "@/components/Header.vue";

  const user = JSON.parse(localStorage.getItem("user") ?? "[]")

  const {
    patients,
    selectedPatient,
    loading,
    errorMessage,
    selectedSpecialism,
    specialisms,
    referralReason,
    isSubmitting,
    submitReferral,
    submitMessage,
    isFormValid,
    treatments,
    selectedTreatment,
    loadingTreatments
  } = useReferral();
</script>
