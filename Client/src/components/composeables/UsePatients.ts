import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import http from '@/services/http'
import type {Patient} from '@/types/patient'
import type {Insurer} from '@/types/insurer'


export function usePatients(user: { id: number; roles: string[] }) {
  const router = useRouter()
  const patients = ref<Patient[]>([])
  const insurers = ref<Insurer[]>([])
  const searchQueryNameId = ref('')
  const searchQueryDob = ref('')
  const filterInsurer = ref('')

  async function fetchPatients() {
    if (user.roles.includes('GP')) {
      const { data } = await http.get<Patient[]>('/employee/own/patients')
      patients.value = data.filter(
        p => !p.firstName.startsWith('deleted_'))
      return data
    }

    if (user.roles.includes('SPEC')) {
      const { data } = await http.get<{ patientId: number }[]>(
        `/appointment/filter-by/specialist/${user.id}`
      )

      const uniqueIds = [...new Set(data.map(a => a.patientId))]

      const responses = await Promise.all(
        uniqueIds.map(id => http.get<Patient>(`/patient/${id}`))
      )

      const responseList: Patient[] = responses.map(res => res.data)

      patients.value = responseList.filter(
        (p: Patient) => !p.firstName.startsWith('deleted_')
      )

      return patients.value
    }
    return []
  }

  const fetchData = async () => {
    try {
      patients.value = await fetchPatients()

      const insurersRes = await http.get<Insurer[]>('/insurer/all')
      insurers.value = insurersRes.data
    } catch (err) {
      console.error('Fout bij ophalen patiënten/verzekeraars', err)
    }
  }

  const formatDateForLabel = (dateStr?: string) => {
    if (!dateStr) return '—'
    try {
      const d = new Date(dateStr)
      return d.toLocaleDateString('nl-NL')
    } catch {
      return dateStr
    }
  }

  const formatDateForFilter = (dateStr?: string) => {
    if (!dateStr) return ''
    const d = new Date(dateStr)
    if (isNaN(d.getTime())) return ''
    const day = `${d.getDate()}`.padStart(2, '0')
    const month = `${d.getMonth() + 1}`.padStart(2, '0')
    const year = d.getFullYear()
    return `${day}-${month}-${year}`
  }

  const normalizeDateSearch = (dateStr: string) => {
    // Remove all whitespace and separators
    const cleaned = dateStr.replace(/\s+/g, '').replace(/[\-/]/g, '')
    // Split into parts (day, month, year)
    // Try to parse the cleaned string as date parts
    const parts = dateStr.split(/[\-/]/).filter(p => p.trim())
    if (parts.length > 0) {
      // Pad each part with leading zeros to normalize
      return parts.map(p => p.padStart(2, '0')).join('')
    }
    return cleaned
  }

  const filteredPatients = computed(() => {
    const qNameId = searchQueryNameId.value.trim()
    const qNameIdLower = qNameId.toLowerCase()
    const qDobRaw = searchQueryDob.value.trim()

    return patients.value.filter(p => {
      const matchesInsurer = filterInsurer.value ? p.insurerId === Number(filterInsurer.value) : true

      // name/id search
      let matchesNameId = true
      if (qNameId) {
        const explicitId = qNameIdLower.startsWith('id:')
        const digitsOnly = /^\d+$/.test(qNameId)
        if (explicitId) {
          const id = Number(qNameIdLower.replace('id:', '').trim())
          matchesNameId = !isNaN(id) ? p.id === id : false
        } else if (digitsOnly) {
          matchesNameId = p.id === Number(qNameId)
        } else {
          matchesNameId = `${p.firstName} ${p.lastName}`.toLowerCase().includes(qNameIdLower)
        }
      }

      // dob search (partial allowed)
      let matchesDob = true
      if (qDobRaw) {
        const dobLabel = formatDateForFilter(p.dateOfBirth)
        if (!dobLabel) {
          matchesDob = false
        } else {
          const dobNorm = dobLabel.replace(/[\-/]/g, '')
          const qDobNorm = normalizeDateSearch(qDobRaw)
          matchesDob = dobNorm.includes(qDobNorm)
        }
      }

      return matchesNameId && matchesDob && matchesInsurer
    })
  })

  const isDobMatch = (p: Patient) => {
    if (!p || !p.dateOfBirth) return false
    if (!searchQueryDob.value) return false
    const dobLabel = formatDateForFilter(p.dateOfBirth)
    if (!dobLabel) return false
    const dobNorm = dobLabel.replace(/[\-/]/g, '')
    const qNorm = normalizeDateSearch(searchQueryDob.value.trim())
    return dobNorm.includes(qNorm)
  }

  const getAge = (dob?: string) => {
    if (!dob) return '-'
    const birth = new Date(dob)
    const today = new Date()
    let age = today.getFullYear() - birth.getFullYear()
    const m = today.getMonth() - birth.getMonth()
    if (m < 0 || (m === 0 && today.getDate() < birth.getDate())) age--
    return age
  }

  const getGender = (genderCode?: number) => {
    switch (genderCode) {
      case 1: return 'Man'
      case 2: return 'Vrouw'
      default: return '-'
    }
  }

  const getInsurerName = (id?: number) => {
    if (!id) return '-'
    const insurer = insurers.value.find(i => i.id === id)
    return insurer ? insurer.name : '-'
  }

  onMounted(fetchData)

  function goToResults(patientId: number) {
      router.push(`/generalpractitioner/patients/${patientId}/results`)
  }
  function goToDossiers(patientId: number) {
    router.push({
      name: 'medicalrecord',
      query: { patientId: patientId.toString() }
    })
  }
  function goBackToDashboard() {
    if (user.roles.includes('GP')) {
      router.push('/generalpractitioner/dashboard')
    } else if (user.roles.includes('SPEC')) {
      router.push('/specialist/dashboard')
    }
  }

  return {
    patients,
    insurers,
    searchQueryNameId,
    searchQueryDob,
    filterInsurer,
    filteredPatients,
    formatDateForLabel,
    formatDateForFilter,
    isDobMatch,
    getAge,
    getGender,
    getInsurerName,
    goToResults,
    goToDossiers,
    fetchData,
    goBackToDashboard
  }
}
