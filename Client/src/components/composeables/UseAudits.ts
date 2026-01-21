import { ref, computed, onMounted } from 'vue'
import http from '@/services/http'
import type { Audit } from '@/types/audit'
import { AuditTypeLabels } from '@/utils/auditTypeLabels'
import { AuditTypeEnum } from '@/types/enums'

export function UseAudits() {
  const audits = ref<Audit[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  // Filters
  const filterType = ref<AuditTypeEnum | ''>('')
  const filterText = ref('')
  const filterDate = ref('')

  // Pagination
  const currentPage = ref(1)
  const itemsPerPage = 10

  const filteredAudits = computed(() =>
    audits.value.filter(a => {
      const typeMatch = filterType.value !== '' ? a.typeEnum === filterType.value : true
      const textMatch = filterText.value ? a.details.toLowerCase().includes(filterText.value.toLowerCase()) : true
      const dateMatch = filterDate.value ? a.createdAt.startsWith(filterDate.value) : true
      return typeMatch && textMatch && dateMatch
    })
  )

  const paginatedAudits = computed(() => {
    const start = (currentPage.value - 1) * itemsPerPage
    return filteredAudits.value.slice(start, start + itemsPerPage)
  })

  const totalPages = computed(() =>
    Math.ceil(filteredAudits.value.length / itemsPerPage)
  )

  const goToPage = (page: number) => {
    currentPage.value = Math.min(Math.max(page, 1), totalPages.value)
  }

  async function fetchAudits() {
    loading.value = true
    try {
      const res = await http.get<Audit[]>('/admin/audit')
      audits.value = res.data
    } catch (err) {
      error.value = "Couldn't fetch audit logs"
    } finally {
      loading.value = false
    }
  }

  onMounted(fetchAudits)

  return {
    loading,
    error,
    filterType,
    filterText,
    filterDate,
    paginatedAudits,
    totalPages,
    currentPage,
    goToPage,
    auditTypeLabels: AuditTypeLabels,
    AuditTypeEnum
  }
}
