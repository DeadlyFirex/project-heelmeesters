<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header
     title="Specialist"
    ></Header>

    <main class="flex-grow flex justify-center items-center p-4">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-8 w-full max-w-5xl mx-auto">
        <Button
          type="button"
          variant="primary"
          class="flex flex-col items-start p-6 shadow-md hover:scale-105 transform transition-all duration-200"
          @click="$router.push('/agenda')"
        >
          <h3 class="text-lg font-semibold mb-2">Agenda</h3>
          <p class="text-sm">Uw afspraken en planning</p>
        </Button>

        <Button
          type="button"
          variant="primary"
          class="flex flex-col items-start p-6 shadow-md hover:scale-105 transform transition-all duration-200"
          @click="$router.push('/specialist/dossiers')"
        >
          <h3 class="text-lg font-semibold mb-2">Dossiers</h3>
          <p class="text-sm">Inzien en beheren van cliëntengegevens</p>
        </Button>

        <Button
          type="button"
          variant="primary"
          class="flex flex-col items-start p-6 shadow-md hover:scale-105 transform transition-all duration-200"
          @click="goTo('/specialist/treatments')"
        >
          <h3 class="text-lg font-semibold mb-2">Behandelingen</h3>
          <p class="text-sm">Behandelprotocollen en voortgang</p>
        </Button>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import { onMounted } from 'vue';

import Header from '@/components/Header.vue';
import Button from '@/components/Buttons/Button.vue'

import http from '@/services/http';

import { type Employee } from '@/types/employee';
import { type Referral } from '@/types/referral';
import { type Treatment } from '@/types/treatment';
import { type Specialism } from '@/types/specialism';
import { type Appointment } from '@/types/appointment';

const router = useRouter();



const goTo = (name: string) => {
  router.push({ name: name });
};

const user = JSON.parse(localStorage.getItem("user") ?? "[]")

onMounted(async () => {
  const patientsResponse = await http.get<Employee[]>('/patient/all');
  const patients = patientsResponse.data;
  localStorage.setItem('patients', JSON.stringify(patients));

  const referralsResponse = await http.get<Referral[]>('/referral/all');
  const referrals = referralsResponse.data;
  localStorage.setItem('referrals', JSON.stringify(referrals));

  const treatmentsResponse = await http.get<Treatment[]>('/treatment/all');
  const treatments = treatmentsResponse.data;
  localStorage.setItem('treatments', JSON.stringify(treatments));

  const specialismsResponse = await http.get<Specialism[]>('/specialism/all');
  const specialisms = specialismsResponse.data;
  localStorage.setItem('specialisms', JSON.stringify(specialisms));

  const appointmentsResponse = await http.get<Appointment[]>(`/appointment/filter-by/specialist/${user.id}`);
  const appointments = appointmentsResponse.data;
  localStorage.setItem('appointments', JSON.stringify(appointments));
})
</script>
