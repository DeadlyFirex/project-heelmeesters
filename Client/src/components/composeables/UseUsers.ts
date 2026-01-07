import { ref, reactive, computed, watch, onMounted } from 'vue'
import http from '@/services/http'
import type { User } from '@/types/user'
import type { Role } from '@/types/role'

export function useUsers(roles: Role[]) {

  /* --------------------------------
   * Roles helpers
   * -------------------------------- */
  const roleById: Record<number, Role> = {}
  roles.forEach(r => (roleById[r.Id] = r))

  /* --------------------------------
   * State
   * -------------------------------- */
  const users = ref<User[]>([])
  const newRoles = reactive<Record<number, string>>({})

  /* --------------------------------
   * Sorting
   * -------------------------------- */
  const sortKey = ref<keyof User>('id')
  const sortAsc = ref(true)

  function sortBy(key: keyof User) {
    if (sortKey.value === key) sortAsc.value = !sortAsc.value
    else {
      sortKey.value = key
      sortAsc.value = true
    }
  }

  /* --------------------------------
   * Filters
   * -------------------------------- */
  const filterId = ref<number | null>(null)
  const filterEmail = ref('')
  const filterRole = ref('')

  /* --------------------------------
   * Computed pipeline
   * -------------------------------- */
  const sortedUsers = computed(() => {
    return [...users.value].sort((a, b) => {
      const aVal = a[sortKey.value]
      const bVal = b[sortKey.value]

      if (typeof aVal === 'string' && typeof bVal === 'string') {
        return sortAsc.value
          ? aVal.localeCompare(bVal)
          : bVal.localeCompare(aVal)
      }

      if (typeof aVal === 'number' && typeof bVal === 'number') {
        return sortAsc.value ? aVal - bVal : bVal - aVal
      }

      return 0
    })
  })

  const filteredUsers = computed(() => {
    return sortedUsers.value.filter(user => {
      const idMatch =
        filterId.value ? user.id === filterId.value : true

      const emailMatch =
        user.email.toLowerCase().includes(filterEmail.value.toLowerCase())

      const roleMatch = filterRole.value
        ? user.roles.some(rid =>
            roleById[rid]?.Name
              .toLowerCase()
              .includes(filterRole.value.toLowerCase())
          )
        : true

      return idMatch && emailMatch && roleMatch
    })
  })

  /* --------------------------------
   * Pagination
   * -------------------------------- */
  const currentPage = ref(1)
  const itemsPerPage = ref(10)

  const totalPages = computed(() =>
    Math.ceil(filteredUsers.value.length / itemsPerPage.value)
  )

  const paginatedUsers = computed(() => {
    const start = (currentPage.value - 1) * itemsPerPage.value
    return filteredUsers.value.slice(start, start + itemsPerPage.value)
  })

  function goToPage(page: number) {
    if (page < 1) page = 1
    if (page > totalPages.value) page = totalPages.value
    currentPage.value = page
  }

  watch(
    [filterId, filterEmail, filterRole, sortKey, sortAsc],
    () => (currentPage.value = 1)
  )

  /* --------------------------------
   * API
   * -------------------------------- */
  async function fetchUsers() {
    const res = await http.get<User[]>('/user/all')
    users.value =
      res.data?.map(user => ({
        ...user,
        roles: user.roles.map(
          r => roles.find(role => role.Id === r)?.Id ?? r
        )
      })) ?? []
  }

  /* --------------------------------
   * Role actions
   * -------------------------------- */
  function addRole(userId: number) {
    const roleCode = newRoles[userId]
    const role = roles.find(r => r.Code === roleCode)
    const user = users.value.find(u => u.id === userId)

    if (!role || !user) return
    if (!user.roles.includes(role.Id)) {
      user.roles.push(role.Id)
    }
    newRoles[userId] = ''
  }

  function removeRole(userId: number, roleId: number) {
    const user = users.value.find(u => u.id === userId)
    if (!user) return
    user.roles = user.roles.filter(r => r !== roleId)
  }

  onMounted(fetchUsers)

  /* --------------------------------
   * Public API
   * -------------------------------- */
  return {
    // data
    users,
    roleById,
    newRoles,

    // filters
    filterId,
    filterEmail,
    filterRole,

    // sorting
    sortKey,
    sortAsc,
    sortBy,

    // pagination
    currentPage,
    totalPages,
    paginatedUsers,
    goToPage,

    // actions
    addRole,
    removeRole,
  }
}
