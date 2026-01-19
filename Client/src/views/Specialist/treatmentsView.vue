<template>
  <Header title="Behandelingen" />
  <div class="view-container">
    <h2 class="page-title">Selecteer uw behandelingen</h2>
    <div class="content-wrapper">
      <div v-if="treatments.length" class="treatment-list">
        <div v-for="treatment in treatments" :key="treatment.id" class="treatment-item">
          <h3>{{ treatment.description }}</h3>
          <button @click="toggleTreatmentSelection(treatment)" :class="{ selected: selectedTreatmentIds.includes(treatment.id) }">
            {{ selectedTreatmentIds.includes(treatment.id) ? 'Geselecteerd' : 'Selecteer' }}
          </button>
        </div>
      </div>
      <p v-else>Behandelingen laden...</p>
      <div class="save-section">
        <div class="save-button-container">
          <button class="save-button" @click="saveSelections">Opslaan</button>
        </div>
        <div class="selected-treatments">
          <h3>Geselecteerde behandelingen:</h3>
          <ul v-if="selectedTreatmentIds.length">
            <li v-for="id in selectedTreatmentIds" :key="id">
              {{ getTreatmentDescriptionById(id) }}
            </li>
          </ul>
          <p v-else>Er zijn geen behandelingen geselecteerd.</p>
        </div>
      </div>
      <div class="navigation">
        <button class="back-button" @click="goBack">Terug</button>
      </div>
      <div v-if="successMessage" class="success-message">
        {{ successMessage }}
      </div>
      <div v-if="errorMessage" class="error-message">
        {{ errorMessage }}
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import Header from '@/components/Header.vue';
import { useTreatments } from '@/components/composables/useTreatments';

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

<style scoped>
.page-title {
  font-size: 24px;
  font-weight: bold;
  text-align: center;
  margin-bottom: 20px;
}

.view-container {
  padding-top: 20px;
}

.content-wrapper {
  display: flex;
  align-items: flex-start;
  justify-content: space-around; /* Adjusted to distribute space evenly */
  padding: 20px; /* Added padding around the content */
}

.treatment-list {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20px;
}

.treatment-item {
  background-color: #f9f9f9;
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 20px;
  width: 300px;
  text-align: center;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.treatment-item h3 {
  margin-bottom: 15px;
  font-size: 18px;
  color: #333;
}

button {
  background-color: #007bff;
  color: white;
  border: none;
  padding: 10px 20px;
  cursor: pointer;
  border-radius: 5px;
}

button.selected {
  background-color: #28a745;
  color: white;
}

button:hover {
  background-color: #0056b3;
}

.save-button {
  background-color: white;
  color: #dc3545;
  border: 2px solid #dc3545;
  padding: 10px 20px;
  cursor: pointer;
  border-radius: 5px;
}

.save-button:hover {
  background-color: #dc3545;
  color: white;
}

.save-section {
  display: flex;
  flex-direction: column;
  align-items: center;
  margin-top: 20px;
  margin-left: 20px; /* Added more space to the left */
}

.save-button-container {
  margin-bottom: 15px;
}

.selected-treatments {
  text-align: center;
  margin-top: 10px;
}

.selected-treatments ul {
  list-style-type: disc;
  padding-left: 20px;
  text-align: left;
}

.navigation {
  margin-bottom: 20px;
}

.back-button {
  background-color: white;
  color: #007bff;
  border: 2px solid #007bff;
  padding: 10px 20px;
  cursor: pointer;
  border-radius: 5px;
}

.back-button:hover {
  background-color: #007bff;
  color: white;
}

.success-message {
  color: #28a745;
  font-size: 16px;
  text-align: center;
  margin-top: 10px;
}

.error-message {
  color: #dc3545;
  font-size: 16px;
  text-align: center;
  margin-top: 10px;
}
</style>
