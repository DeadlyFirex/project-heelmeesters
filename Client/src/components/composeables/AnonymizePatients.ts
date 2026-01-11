import { ref, computed, watch, onMounted } from 'vue'
import http from '@/services/http'

export interface Patient {
  id: number
  firstName: string
  lastName: string
  email: string
  dateOfBirth: string
  userId: number
  insurerId: number
  generalPractitionerId: number
}

export function usePatients() {
  // --- State ---
  const patients = ref<Patient[]>([])

  // --- Filters ---
  const filterId = ref<number | null>(null)
  const filterName = ref('')
  const filterEmail = ref('')

  // --- Sorting ---
  const sortKey = ref<keyof Patient>('id')
  const sortAsc = ref(true)

  function sortBy(key: keyof Patient) {
    if (sortKey.value === key) sortAsc.value = !sortAsc.value
    else {
      sortKey.value = key
      sortAsc.value = true
    }
  }

  // --- Helpers ---
  function formatDate(date: string) {
    return new Date(date).toLocaleDateString()
  }

  // --- Computed ---
  const sortedPatients = computed(() => {
    return [...patients.value].sort((a, b) => {
      const aVal = a[sortKey.value]
      const bVal = b[sortKey.value]

      if (typeof aVal === 'string' && typeof bVal === 'string') {
        return sortAsc.value ? aVal.localeCompare(bVal) : bVal.localeCompare(aVal)
      }

      if (typeof aVal === 'number' && typeof bVal === 'number') {
        return sortAsc.value ? aVal - bVal : bVal - aVal
      }

      return 0
    })
  })

  const filteredPatients = computed(() => {
    return sortedPatients.value.filter(patient => {
      const idMatch = filterId.value ? patient.id === filterId.value : true
      const nameMatch = filterName.value
        ? `${patient.firstName} ${patient.lastName}`.toLowerCase().includes(filterName.value.toLowerCase())
        : true
      const emailMatch = filterEmail.value
        ? patient.email.toLowerCase().includes(filterEmail.value.toLowerCase())
        : true
      return idMatch && nameMatch && emailMatch
    })
  })

  // --- Pagination ---
  const currentPage = ref(1)
  const itemsPerPage = ref(10)
  const totalPages = computed(() => Math.max(1, Math.ceil(filteredPatients.value.length / itemsPerPage.value)))

  const paginatedPatients = computed(() => {
    const start = (currentPage.value - 1) * itemsPerPage.value
    return filteredPatients.value.slice(start, start + itemsPerPage.value)
  })

  function goToPage(page: number) {
    if (page < 1) page = 1
    if (page > totalPages.value) page = totalPages.value
    currentPage.value = page
  }

  watch([filterId, filterName, filterEmail, sortKey, sortAsc], () => (currentPage.value = 1))

  // --- API ---
  async function fetchPatients() {
    try {
      const res = await http.get<Patient[]>('/patient/all')
      patients.value = res.data
    } catch (err) {
      console.error('Failed to fetch patients', err)
    }
  }

  async function anonymizePatient(id: number) {
    if (!confirm('Weet je zeker dat je deze patiënt wilt anonimiseren?')) return

    try {
      await http.patch(`/admin/${id}/anonymize`)
      alert(`Patient ${id} is geanonimiseerd`)

      // verwijder direct uit tabel
      patients.value = patients.value.filter(p => p.id !== id)
    } catch (err) {
      console.error('Failed to anonymize patient', err)
      alert('Kon patiënt niet anonimiseren')
    }
  }

  onMounted(fetchPatients)

  return {
    // data
    patients,
    filterId,
    filterName,
    filterEmail,
    sortKey,
    sortAsc,
    currentPage,
    itemsPerPage,
    totalPages,
    paginatedPatients,
    // methods
    sortBy,
    goToPage,
    formatDate,
    fetchPatients,
    anonymizePatient,
  }
}
