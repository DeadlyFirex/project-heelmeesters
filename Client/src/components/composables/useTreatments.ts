import { ref, watch } from 'vue';
import { useRoute } from 'vue-router';
import http from '@/services/http';
import { type Treatment } from '@/types/treatment';
import { type Employee } from '@/types/employee';

export function useTreatments() {
  const treatments = ref<Treatment[]>([]);
  const selectedTreatmentIds = ref<number[]>([]);
  const employeeId = ref<number | null>(null);
  const errorMessage = ref('');
  const successMessage = ref('');
  const route = useRoute();

  const fetchData = async () => {
    errorMessage.value = '';
    successMessage.value = '';
    await fetchTreatments();
    await fetchEmployeeId();
  };

  const fetchTreatments = async () => {
    try {
      const response = await http.get<Treatment[]>('/treatment/all');
      treatments.value = response.data;
    } catch (error) {
      errorMessage.value = 'Er is een fout opgetreden bij het ophalen van de behandelingen.';
    }
  };

  const fetchEmployeeId = async () => {
    try {
      const response = await http.get<Employee>('/employee/own', {
        headers: {
          'Cache-Control': 'no-cache',
        },
      });
      employeeId.value = response.data.id;

      if (response.data.treatmentIds) {
        selectedTreatmentIds.value = response.data.treatmentIds;
      }
    } catch (error) {
      console.error('Failed to fetch employee data:', error);
      errorMessage.value = 'Er is een fout opgetreden bij het ophalen van de medewerker gegevens.';
    }
  };

  const toggleTreatmentSelection = (treatment: Treatment) => {
    const index = selectedTreatmentIds.value.indexOf(treatment.id);
    if (index === -1) {
      selectedTreatmentIds.value.push(treatment.id);
    } else {
      selectedTreatmentIds.value.splice(index, 1);
    }
  };

  const removeTreatmentSelection = (id: number) => {
    const index = selectedTreatmentIds.value.indexOf(id);
    if (index !== -1) {
      selectedTreatmentIds.value.splice(index, 1);
    }
  };

  const deleteTreatment = async (id: number) => {
    if (window.confirm('Weet u zeker dat u deze behandeling wilt verwijderen?')) {
      try {
        await http.del(`/treatment/${id}`);
        treatments.value = treatments.value.filter(t => t.id !== id);
        removeTreatmentSelection(id);
        successMessage.value = 'Behandeling succesvol verwijderd.';
      } catch (error: any) {
        errorMessage.value = error.response?.data?.message || 'Er is een fout opgetreden bij het verwijderen van de behandeling.';
      }
    }
  };

  const saveSelections = async () => {
    if (!employeeId.value) {
      errorMessage.value = 'Er is geen medewerker geselecteerd.';
      return;
    }
    try {
      await http.post(`/employee/${employeeId.value}/assign-treatments`, {
        treatmentIds: selectedTreatmentIds.value,
      });
      successMessage.value = 'Behandelingen succesvol toegewezen.';
    } catch (error) {
      console.error(error);
      errorMessage.value = 'Er is een fout opgetreden bij het toewijzen van de behandelingen.';
    }
  };

  const getTreatmentDescriptionById = (id: number) => {
    const treatment = treatments.value.find(t => t.id === id);
    return treatment ? treatment.description : 'Onbekende behandeling';
  };

  watch(
    () => route.name,
    async (routeName) => {
      if (routeName === 'specialist-treatments') {
        await fetchData();
      }
    },
    { immediate: true }
  );

  return {
    treatments,
    selectedTreatmentIds,
    errorMessage,
    successMessage,
    toggleTreatmentSelection,
    removeTreatmentSelection,
    deleteTreatment,
    saveSelections,
    getTreatmentDescriptionById,
  };
}
