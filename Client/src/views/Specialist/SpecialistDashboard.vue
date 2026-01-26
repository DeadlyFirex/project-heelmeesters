<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header title="Specialist" :roles="user.roles"></Header>

    <main class="grow flex justify-center items-center p-4">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-8 w-full max-w-5xl mx-auto">
        <div class="md:col-span-3 bg-white p-6 rounded-lg shadow">
          <h2 class="text-xl font-semibold mb-4">Mijn Behandelingen</h2>
          <div v-if="assignedTreatments.length > 0" class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-4">
            <div v-for="treatment in assignedTreatments" :key="treatment.id" class="p-4 border rounded-lg">
              <h3 class="font-bold">{{ treatment.description }}</h3>
            </div>
          </div>
          <p v-else>
            U heeft nog geen behandelingen geselecteerd. Ga naar <router-link to="/specialist/treatments" class="text-blue-600 hover:underline">Behandelingen</router-link> om uw selectie te maken.
          </p>
        </div>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
  import { onMounted, ref, watch } from 'vue';
  import { useRoute } from 'vue-router';

  import Header from '@/components/Header.vue';
  import http from '@/services/http';

  import { type Employee } from '@/types/employee';
  import { type Treatment } from '@/types/treatment';

  const user = JSON.parse(localStorage.getItem("user") ?? "[]")
  const assignedTreatments = ref<Treatment[]>([]);
  const route = useRoute();

  const fetchDashboardData = async () => {
    try {
      const treatmentsResponse = await http.get<Treatment[]>('/treatment/all');
      const allTreatments = treatmentsResponse.data;

      const employeeResponse = await http.get<Employee>('/employee/own');
      const specialist = employeeResponse.data;

      assignedTreatments.value = [];
      if (specialist.treatmentIds && specialist.treatmentIds.length > 0) {
        assignedTreatments.value = allTreatments.filter(treatment =>
          specialist.treatmentIds.includes(treatment.id)
        );
      }
    } catch (error) {
      console.error('Dashboard data loading failed:', error);
    }
  };

  onMounted(fetchDashboardData);

  //watch(
  //  () => route.name,
  //  (routeName) => {
  //    if (routeName === 'specialist-dashboard') {
  //      fetchDashboardData();
  //    }
  //  }
  //);
</script>
