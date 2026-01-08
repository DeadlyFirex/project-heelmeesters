// /src/composables/useEmployees.ts
import { ref, computed, onMounted } from 'vue'
import http from '@/services/http'
import type { User } from '@/types/user'
import type { Role } from '@/types/role'

export function useEmployees(roles: Role[]) {
  const employees = ref<User[]>([])
  const filterId = ref<number | null>(null)
  const filterEmail = ref('')
  const filterRole = ref('')
  const currentPage = ref(1)
  const itemsPerPage = 10

  const roleById: Record<number, Role> = {}
  roles.forEach(r => (roleById[r.Id] = r))

  const filteredEmployees = computed(() =>
    employees.value.filter(u => {
      const idMatch = filterId.value ? u.id === filterId.value : true
      const emailMatch = u.email.toLowerCase().includes(filterEmail.value.toLowerCase())
      const roleMatch = filterRole.value
        ? u.roles.some(rid => roleById[rid]?.Name.toLowerCase().includes(filterRole.value.toLowerCase()))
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
        roles: user.roles.map(r => roles.find(role => role.Id === r)?.Id ?? r),
        //active: true
      })) ?? []
  }

async function toggleEmployee(user: User) {
  try {
    if (user.active) {
      // Deactiveren
      await http.del(`/admin/employee/${user.id}/active`)
      user.active = false
    } else {
      // Activeren
      await http.patch(`/admin/employee/${user.id}/active`)
      user.active = true
    }
  } catch (error) {
    console.error('Kon employee status niet wijzigen', error)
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
