<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Patiënt"  :roles="user.roles"></Header>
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
    const employeesResponse = await http.get<Employee[]>('/employee/all');
    const employees = employeesResponse.data;
    localStorage.setItem('employees', JSON.stringify(employees));

    const referralsResponse = await http.get<Referral[]>('/referral/own');
    const referrals = referralsResponse.data;
    localStorage.setItem('referrals', JSON.stringify(referrals));

    const treatmentsResponse = await http.get<Treatment[]>('/treatment/all');
    const treatments = treatmentsResponse.data;
    localStorage.setItem('treatments', JSON.stringify(treatments));

    const specialismsResponse = await http.get<Specialism[]>('/specialism/all');
    const specialisms = specialismsResponse.data;
    localStorage.setItem('specialisms', JSON.stringify(specialisms));

    const appointmentsResponse = await http.get<Appointment[]>(`/appointment/filter-by/patient/${user.id}`);
    const appointments = appointmentsResponse.data;
    localStorage.setItem('appointments', JSON.stringify(appointments));
  })
</script>
