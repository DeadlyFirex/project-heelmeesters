<template>
  <Header title="Behandelingen" />
  <div class="view-container">
    <div class="top-section">
      <button class="back-button" @click="goBack">Terug</button>
      <button class="save-button" @click="saveSelections">Opslaan</button>
    </div>

    <div class="content-wrapper">
      <div class="selected-treatments-section">
        <h3>Geselecteerde behandelingen:</h3>
        <ul v-if="selectedTreatmentIds.length">
          <li v-for="id in selectedTreatmentIds" :key="id" class="selected-treatment-item">
            <span>{{ getTreatmentDescriptionById(id) }}</span>
          </li>
        </ul>
        <p v-else>Er zijn geen behandelingen geselecteerd.</p>
      </div>

      <div class="treatment-list-section">
        <h2 class="page-title">Behandelingen</h2>
        <div v-if="treatments.length" class="treatment-list">
          <div v-for="treatment in treatments" :key="treatment.id" class="treatment-item">
            <button @click.stop="deleteTreatment(treatment.id)" class="delete-treatment-button" aria-label="Verwijder behandeling">×</button>
            <h3>{{ treatment.description }}</h3>
            <button @click="toggleTreatmentSelection(treatment)" :class="{ selected: selectedTreatmentIds.includes(treatment.id) }">
              {{ selectedTreatmentIds.includes(treatment.id) ? 'Geselecteerd' : 'Selecteer' }}
            </button>
          </div>
        </div>
        <p v-else>Behandelingen laden...</p>
      </div>
    </div>

    <div v-if="successMessage" class="success-message">
      {{ successMessage }}
    </div>
    <div v-if="errorMessage" class="error-message">
      {{ errorMessage }}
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
  deleteTreatment,
  saveSelections,
  getTreatmentDescriptionById,
} = useTreatments();

const router = useRouter();
const goBack = () => {
  router.go(-1);
};
</script>

<style scoped>
.view-container {
  padding: 20px;
}

.top-section {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.content-wrapper {
  display: flex;
  gap: 20px;
}

.selected-treatments-section {
  flex: 1;
}

.treatment-list-section {
  flex: 2;
}

.page-title {
  font-size: 24px;
  font-weight: bold;
  text-align: center;
  margin-bottom: 20px;
}

.treatment-list {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
  gap: 20px;
}

.treatment-item {
  position: relative;
  background-color: #f9f9f9;
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 20px;
  padding-top: 35px;
  text-align: center;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.delete-treatment-button {
  position: absolute;
  top: 8px;
  right: 8px;
  background-color: transparent;
  color: #dc3545;
  border: none;
  width: 28px;
  height: 28px;
  cursor: pointer;
  font-weight: bold;
  font-size: 24px;
  line-height: 1;
  padding: 0;
  margin: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.2s;
  z-index: 10;
}

.delete-treatment-button:hover {
  color: #a71d2a;
  transform: scale(1.2);
}

.delete-treatment-button:focus {
  outline: 2px solid #dc3545;
  outline-offset: 2px;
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
  background-color: #28a745;
  color: white;
}

.save-button:hover {
  background-color: #218838;
}

.back-button {
  background-color: #6c757d;
  color: white;
}

.back-button:hover {
  background-color: #5a6268;
}

.selected-treatments ul {
  list-style-type: none;
  padding-left: 0;
}

.selected-treatment-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 5px 0;
}

.success-message, .error-message {
  text-align: center;
  margin-top: 20px;
  font-size: 16px;
}

.success-message {
  color: #28a745;
}

.error-message {
  color: #dc3545;
}
</style>
