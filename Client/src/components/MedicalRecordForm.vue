<template>
  <form @submit.prevent="submitForm" class="space-y-4">
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1" for="patientId">
        Patient
      </label>
      <select
        id="patientId"
        v-model.number="form.PatientId"
        required
        class="w-full border border-gray-300 rounded px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500"
      >
        <option value="" disabled>Selecteer Patient</option>
        <option v-for="p in patients" :key="p.id" :value="p.id">
          {{ p.firstName }} {{ p.lastName }} (ID: {{ p.id }})
        </option>
      </select>
    </div>

    <!-- Other fields -->
    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Beschrijving</label>
      <textarea v-model="form.Description" class="w-full border rounded px-3 py-2" rows="3"></textarea>
    </div>

    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Diagnose</label>
      <textarea v-model="form.Diagnoses" class="w-full border rounded px-3 py-2" rows="3"></textarea>
    </div>

    <div>
      <label class="block text-sm font-medium text-gray-700 mb-1">Medische resultaten</label>
      <textarea v-model="form.MedicalReports" class="w-full border rounded px-3 py-2" rows="3"></textarea>
    </div>

    <button type="submit" class="w-full bg-blue-600 text-white px-6 py-2 rounded hover:bg-blue-700 transition">
      Voeg toe aan Medisch Dossier
    </button>

    <div v-if="error" class="mt-4 text-red-600 font-medium text-center">{{ error }}</div>
    <div v-if="success" class="mt-4 text-green-600 font-medium text-center">
      Medisch dossier succesvol aangevuld!
    </div>
  </form>
</template>

<script setup lang="ts">
import type { MedicalRecord } from '@/types/medicalrecord'
import type { Patient, MedicalRecordCreateForm } from '@/components/composeables/UseCreateMedicalRecord';

const props = defineProps<{
  form: MedicalRecordCreateForm;
  patients: Patient[];
  error: string;
  success: MedicalRecord | null;
  submitForm: () => void;
}>();
</script>
