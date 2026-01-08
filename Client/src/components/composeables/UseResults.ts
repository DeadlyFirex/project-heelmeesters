import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import http from '@/services/http'
import type { Appointment } from '@/types/appointment'
import type { Employee } from '@/types/employee'

export function useResults() {
  const route = useRoute()
  const patientId = Number(route.params.id)

  const results = ref<Appointment[]>([])
  const specialistsById = ref<Record<number, Employee>>({})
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

      const withResults = data.filter(a => a.result)
      results.value = withResults

      for (const appointment of withResults) {
        const specialistId = appointment.specialistId

        if (!specialistsById.value[specialistId]) {
          const { data: specialist } = await http.get<Employee>(
            `/employee/${specialistId}`
          )
          specialistsById.value[specialistId] = specialist
        }
      }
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
    formatDate,
    specialistsById
  }
}
