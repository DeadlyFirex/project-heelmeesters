<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Specialist" :roles="user.roles"></Header>

    <main class="grow flex justify-center items-center p-4">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-8 w-full max-w-5xl mx-auto">
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
  import { onMounted } from 'vue';

  import Header from '@/components/Header.vue';

  import http from '@/services/http';

  import { type Employee } from '@/types/employee';
  import { type Referral } from '@/types/referral';
  import { type Treatment } from '@/types/treatment';
  import { type Specialism } from '@/types/specialism';
  import { type Appointment } from '@/types/appointment';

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
