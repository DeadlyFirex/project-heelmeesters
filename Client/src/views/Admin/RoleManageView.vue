<template>
  <Header
    title="Administrator"
    :roles="currentUser.roles.map(r => roleById[r]?.Code ?? r.toString())"
  />

  <div class="w-full flex justify-center">
    <div class="max-w-4xl w-full px-4 py-6 space-y-6">

      <h2 class="text-2xl font-bold">Gebruikers</h2>

      <UserFilters
        v-model:filterId="filterId"
        v-model:filterEmail="filterEmail"
        v-model:filterRole="filterRole"
        :roles="roles"
      />

    <UserTable
      :users="paginatedUsers"
      :roles="roles"
      :role-by-id="roleById"
      :new-roles="newRoles"
      :availableRolesForUser="availableRolesForUser"
      @add-role="addRole"
      @remove-role="removeRole"
      @sort="sortBy"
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
import UserTable from '@/components/Admin/UserTable.vue'
import PaginationControls from '@/components/Admin/PaginationControls.vue'

import { useUsers } from '@/components/composeables/UseUsers'
import type { Role } from '@/types/role'
import type { User } from '@/types/user'
import { ref } from 'vue'

const roles: Role[] = [
  { Id: 1, Name: "Patient", Description: "", Code: "PAT" },
  { Id: 2, Name: "Huisarts", Description: "", Code: "GP" },
  { Id: 3, Name: "Specialist", Description: "", Code: "SPEC" },
  { Id: 4, Name: "Administration", Description: "", Code: "ADT" },
  { Id: 5, Name: "Admin", Description: "", Code: "ADM" }
]

const currentUser = ref<User>(
  JSON.parse(localStorage.getItem('user') ?? '{}')
)

const {
  roleById,
  newRoles,
  filterId,
  filterEmail,
  filterRole,
  sortKey,
  sortAsc,
  paginatedUsers,
  currentPage,
  totalPages,
  sortBy,
  goToPage,
  addRole,
  removeRole,
  availableRolesForUser
} = useUsers(roles)
</script>
