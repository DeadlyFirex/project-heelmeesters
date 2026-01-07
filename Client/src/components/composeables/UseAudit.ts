import type { Audit } from '@/types/audit'
import http from '@/services/http'
import { ref } from 'vue'

export function useAudit() {
  const audits = ref<Audit[]>([])
  const isLoading = ref(false)

  const fetchAudits = async () => {
    isLoading.value = true
    try {
      const { data } = await http.get<Audit[]>('/audit/all')
      audits.value = data
    } catch (error) {
      console.error('Audit trail could not be loaded', error)
    } finally {
      isLoading.value = false
    }
  }

  const formatDate = (dateString: string) =>
    new Date(dateString).toLocaleString()

  const formatAuditType = (type: number) => {
    switch (type) {
      case 0: return 'Gebruiker aangemaakt'
      case 1: return 'Gebruiker bekeken'
      case 2: return 'Gebruiker gewijzigd'
      case 3: return 'Gebruiker verwijderd'
      case 4: return 'Inloggen'
      case 5: return 'Uitloggen'
      case 6: return 'Mislukte login'
      case 7: return 'Wachtwoord gewijzigd'
      case 8: return 'Rol toegewezen'
      case 9: return 'Rol verwijderd'
      case 10: return 'Registratie'
      case 11: return 'Mislukte registratie'
      default: return 'Onbekende actie'
    }
  }

  return {
    audits,
    fetchAudits,
    isLoading,
    formatDate,
    formatAuditType
  }
}
