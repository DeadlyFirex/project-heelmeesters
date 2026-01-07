<template>
  <Header
    title="Administrator"
    :roles="currentUser.roles.map(r => roleById[r]?.Code ?? r.toString())"
  />

  <div class="w-full flex justify-center">
    <div class="max-w-4xl w-full px-4 py-6 space-y-6">

      <h2 class="text-2xl font-bold">Gebruikers</h2>

      <UserFilters
        :roles="roles"
        :filter-id="filterId"
        :filter-email="filterEmail"
        :filter-role="filterRole"
        @update:filterId="v => filterId = v"
        @update:filterEmail="v => filterEmail = v"
        @update:filterRole="v => filterRole = v"
      />

      <EmployeeTable
        :employees="paginatedEmployees"
        :roleById="roleById"
        @toggle-active="toggleEmployee"
      />

      <PaginationControls
        :current-page="currentPage"
        :total-pages="totalPages"
        @go="goToPage"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import Header from '@/components/Header.vue'
import UserFilters from '@/components/Admin/UserFilters.vue'
import PaginationControls from '@/components/Admin/PaginationControls.vue'
import EmployeeTable from '@/components/Admin/EmployeeTable.vue'
import type { Role } from '@/types/role'
import { ref } from 'vue'
import { useEmployees } from '@/components/composeables/UseEmployees'

// Current user
import type { User } from '@/types/user'
const currentUser = ref<User>(JSON.parse(localStorage.getItem('user') ?? '{}'))

// Rollen
const roles: Role[] = [
  { Id: 1, Name: "Patient", Description: "", Code: "PAT" },
  { Id: 2, Name: "Huisarts", Description: "", Code: "GP" },
  { Id: 3, Name: "Specialist", Description: "", Code: "SPEC" },
  { Id: 4, Name: "Administration", Description: "", Code: "ADT" },
  { Id: 5, Name: "Admin", Description: "", Code: "ADM" }
]

// Composable
const {
  filterId,
  filterEmail,
  filterRole,
  currentPage,
  paginatedEmployees,
  totalPages,
  goToPage,
  toggleEmployee,
  roleById,
} = useEmployees(roles)
</script>
