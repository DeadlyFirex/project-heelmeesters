import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import http from '@/services/http'
import type { Appointment } from '@/types/appointment'

export function useResults() {
  const route = useRoute()
  const patientId = Number(route.params.id)

  const results = ref<Appointment[]>([])
  const hasAccess = ref(true)
  const isLoading = ref(false)

   function formatDate(date: string) {
    return new Date(date).toLocaleDateString('nl-NL')
  }

  async function fetchResults() {
    isLoading.value = true

    try {
      const { data } = await http.get<Appointment[]>(
        `/appointment/filter-by/patient/${patientId}`
      )
      results.value = data.filter(a => a.result)
    } catch (error) {
      hasAccess.value = false
    } finally {
      isLoading.value = false
    }
  }

  onMounted(fetchResults)

  return {
    results,
    hasAccess,
    isLoading,
    formatDate
  }
}
