<template>
  <Header title="Behandelingen" />
  <div class="p-5">
    <div class="flex justify-between items-center mb-5">
      <button class="bg-gray-600 text-white border-none px-5 py-2.5 cursor-pointer rounded hover:bg-gray-700" @click="goBack">Terug</button>
      <button class="bg-green-600 text-white border-none px-5 py-2.5 cursor-pointer rounded hover:bg-green-700" @click="saveSelections">Opslaan</button>
    </div>

    <div class="flex gap-5">
      <div class="flex-1">
        <h3>Geselecteerde behandelingen:</h3>
        <ul v-if="selectedTreatmentIds.length" class="list-none pl-0">
          <li v-for="id in selectedTreatmentIds" :key="id" class="flex justify-between items-center py-1.5">
            <span>{{ getTreatmentDescriptionById(id) }}</span>
          </li>
        </ul>
        <p v-else>Er zijn geen behandelingen geselecteerd.</p>
      </div>

      <div class="flex-[2]">
        <h2 class="text-2xl font-bold text-center mb-5">Behandelingen</h2>
        <div v-if="successMessage" class="text-center mt-5 text-base text-green-600">
          {{ successMessage }}
        </div>
        <div v-if="errorMessage" class="text-center mt-5 text-base text-red-600">
          {{ errorMessage }}
        </div>
        <div v-if="treatments.length" class="grid grid-cols-[repeat(auto-fill,minmax(250px,1fr))] gap-5">
          <div v-for="treatment in treatments" :key="treatment.id" class="relative bg-gray-50 border border-gray-300 rounded-lg p-5 text-center shadow-sm">
            <h3 class="mb-4 text-lg text-gray-800">{{ treatment.description }}</h3>
            <button 
              @click="toggleTreatmentSelection(treatment)" 
              :class="selectedTreatmentIds.includes(treatment.id) 
                ? 'bg-green-600 hover:bg-green-700 text-white border-none px-5 py-2.5 cursor-pointer rounded' 
                : 'bg-blue-600 hover:bg-blue-700 text-white border-none px-5 py-2.5 cursor-pointer rounded'">
              {{ selectedTreatmentIds.includes(treatment.id) ? 'Geselecteerd' : 'Selecteer' }}
            </button>
          </div>
        </div>
        <p v-else>Behandelingen laden...</p>
      </div>
    </div>

    <div v-if="successMessage" class="text-center mt-5 text-base text-green-600">
      {{ successMessage }}
    </div>
    <div v-if="errorMessage" class="text-center mt-5 text-base text-red-600">
      {{ errorMessage }}
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import Header from '@/components/Header.vue';
import { useTreatments } from '@/components/composeables/UseTreatments';

const {
  treatments,
  selectedTreatmentIds,
  errorMessage,
  successMessage,
  toggleTreatmentSelection,
  saveSelections,
  getTreatmentDescriptionById,
} = useTreatments();

const router = useRouter();
const goBack = () => {
  router.go(-1);
};
</script>

