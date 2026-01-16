import { ref, onMounted } from 'vue'
import http from '@/services/http'
import type { MedicalRecord } from '@/types/medicalrecord'

export function useMedicalRecords() {
  const medicalRecords = ref<MedicalRecord[]>([])
  const loading = ref(true)
  const error = ref('')

  function formatDate(date: string) {
    return new Date(date).toLocaleDateString('nl-NL')
  }

  const fetchMedicalRecords = async () => {
    loading.value = true
    error.value = ''

    try {
      const res = await http.get<MedicalRecord[]>('/medicalRecord/own')
      medicalRecords.value = res.data
    } catch (e: any) {
      console.error(e)
      error.value = e?.response?.data?.error ?? 'Failed to fetch medical records'
    } finally {
      loading.value = false
    }
  }

  onMounted(fetchMedicalRecords)

  return { medicalRecords, loading, error, fetchMedicalRecords, formatDate }
}
