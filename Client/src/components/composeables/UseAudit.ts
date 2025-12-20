import { ref, onMounted } from 'vue'
import type { Audit } from '@/types/audit'
import http from '@/services/http'

export function useAudit() {
  const audits = ref<Audit[]>([])
  const isLoading = ref(false)

  const fetchAudits = async () => {
    isLoading.value = true
    try {
      const { data } = await http.get<Audit[]>('/audit/all')
      audits.value = data
    } catch (error) {
      console.error('Audittrail ophalen mislukt', error)
    } finally {
      isLoading.value = false
    }
  }

  const formatDate = (dateString: string) =>
    new Date(dateString).toLocaleString()

  onMounted(fetchAudits)

  return {
    audits,
    isLoading,
    formatDate
  }
}
