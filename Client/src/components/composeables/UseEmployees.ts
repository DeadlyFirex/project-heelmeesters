//TODO refactor this if enough time
import { ref, computed, onMounted } from 'vue'
import http from '@/services/http'
import type { User } from '@/types/user'
import type { Role } from '@/types/role'

export function useEmployees(roles: Role[]) {
  const employees = ref<User[]>([])
  const filterId = ref<number | null>(null)
  const filterEmail = ref('')
  const filterRole = ref<number | null>(null)
  const currentPage = ref(1)
  const itemsPerPage = 10

  const roleById: Record<number, Role> = {}
  roles.forEach(r => (roleById[r.Id] = r))

  // Helper om role codes naar IDs te mappen
  function mapRoleCodesToIds(roleCodes: string[]): number[] {
    return roleCodes
      .map(code => roles.find(r => r.Code === code)?.Id)
      .filter((id): id is number => id !== undefined)
  }

  const filteredEmployees = computed(() =>
    employees.value.filter(u => {
      const idMatch = filterId.value !== null ? u.id === filterId.value : true
      const emailMatch = u.email
        .toLowerCase()
        .includes(filterEmail.value.toLowerCase())
      const roleMatch =
        filterRole.value !== null
          ? u.roles.includes(filterRole.value)
          : true
      return idMatch && emailMatch && roleMatch
    })
  )

  const paginatedEmployees = computed(() => {
    const start = (currentPage.value - 1) * itemsPerPage
    return filteredEmployees.value.slice(start, start + itemsPerPage)
  })

  const totalPages = computed(() => Math.ceil(filteredEmployees.value.length / itemsPerPage))
  const goToPage = (page: number) => {
    currentPage.value = Math.min(Math.max(page, 1), totalPages.value)
  }

  async function fetchEmployees() {
    const res = await http.get<User[]>('/employee/all')
    employees.value =
      res.data?.map(user => ({
        ...user,
        roles: mapRoleCodesToIds(user.roles as unknown as string[]),
    })) ?? []
  }
  async function toggleEmployee(user: User) {
    try {
      if (user.active) {
        await http.del(`/admin/employee/${user.id}/active`)
        user.active = false
      } else {
        await http.patch(`/admin/employee/${user.id}/active`)
        user.active = true
      }
    } catch (error) {
      console.error('Could not change employee status', error)
    }
  }

  onMounted(fetchEmployees)

  return {
    employees,
    filterId,
    filterEmail,
    filterRole,
    currentPage,
    paginatedEmployees,
    totalPages,
    goToPage,
    toggleEmployee,
    roleById,
  }
}
