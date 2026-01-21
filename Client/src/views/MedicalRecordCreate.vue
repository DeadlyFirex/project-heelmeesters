<template>
  <div class="min-h-screen flex flex-col">
    <Header v-if="user.roles.includes('GP')" title="Huisarts" :roles="user.roles" />
    <Header v-else-if="user.roles.includes('SPEC')" title="Specialist" :roles="user.roles" />

    <div class="flex-1 flex items-center justify-center">
      <div class="w-full max-w-3xl p-6 bg-white shadow rounded">
        <h2 class="text-2xl font-semibold mb-6 text-center">Vul Medisch Dossier Aan</h2>

        <MedicalRecordForm
          :form="form"
          :patients="patients"
          :error="error"
          :success="success"
          :submitForm="submitForm"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import Header from '@/components/Header.vue';
import MedicalRecordForm from '@/components/MedicalRecordForm.vue';
import { useMedicalRecord } from '@/components/composeables/UseCreateMedicalRecord';

// Get current user
const userJson = localStorage.getItem('user');
const user = userJson ? JSON.parse(userJson) : { id: 0, roles: [] };

const { form, patients, error, success, submitForm } = useMedicalRecord(user);
</script>
