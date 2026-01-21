import { reactive, ref, onMounted } from 'vue';
import http from '@/services/http';

export interface Patient {
  id: number;
  firstName: string;
  lastName: string;
}

export interface MedicalRecordCreateForm {
  PatientId: number;
  Description?: string;
  Diagnoses?: string;
  MedicalReports?: string;
}

export interface MedicalRecordFetchResponse {
  Id: number;
  PatientId: number;
  EmployeeId: number;
  CreatedAt: string;
  Description?: string;
  Diagnoses?: string;
  MedicalReports?: string;
}

export function useMedicalRecord(user: { id: number; roles: string[] }) {
  const form = reactive<MedicalRecordCreateForm>({
    PatientId: 0,
    Description: '',
    Diagnoses: '',
    MedicalReports: ''
  });

  const patients = ref<Patient[]>([]);
  const error = ref('');
  const success = ref<MedicalRecordFetchResponse | null>(null);

  const fetchPatients = async () => {
    try {
      if (user.roles.includes('GP')) {
        const res = await http.get<Patient[]>('/employee/own/patients');
        patients.value = res.data;
      } else if (user.roles.includes('SPEC')) {
        const res = await http.get<{ patientId: number }[]>(
          `/appointment/filter-by/specialist/${user.id}`
        );

        const patientIds = Array.from(new Set(res.data.map(a => a.patientId)));
        const patientRequests = patientIds.map(id => http.get<Patient>(`/patient/${id}`));
        const patientResponses = await Promise.all(patientRequests);

        patients.value = patientResponses.map(r => r.data);
      }
    } catch (err: any) {
      console.error(err);
      error.value = 'Failed to fetch patients';
    }
  };

  const MIN_LENGTH = 10;

  const hasMinLength = (value?: string) =>
    !!value && value.trim().length >= MIN_LENGTH;

  const submitForm = async () => {
    error.value = '';
    success.value = null;

    if (!form.PatientId) {
      error.value = 'Please select a patient';
      return;
    }

    if (
      !hasMinLength(form.Description) &&
      !hasMinLength(form.Diagnoses) &&
      !hasMinLength(form.MedicalReports)
    ) {
      error.value =
        'Minimaal 1 van de 3 velden moet 10 karakters of meer zijn.';
      return;
    }

    try {
      const payload = { ...form, EmployeeId: user.id };
      const response = await http.post<MedicalRecordFetchResponse>('/medicalRecord/create', payload);
      success.value = response.data;

      form.PatientId = 0;
      form.Description = '';
      form.Diagnoses = '';
      form.MedicalReports = '';
    } catch (err: any) {
      console.error(err);
      error.value = err?.response?.data?.error || 'An unexpected error occurred';
    }
  };

  onMounted(fetchPatients);

  return { form, patients, error, success, submitForm };
}
