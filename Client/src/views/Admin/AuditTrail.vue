<template>
  <Header
    title="Administrator"
    :roles="currentUser.roles.map(r => roleById[r]?.Code ?? r.toString())"
  />

  <div class="flex justify-center">
    <section class="p-4 max-w-6xl mx-auto space-y-6">
      <h2 class="text-2xl font-bold">Audit log</h2>

      <!-- Filters component -->
      <AuditFilters
        :filter-type="filterType"
        :filter-text="filterText"
        :filter-date="filterDate"
        :audit-type-labels="auditTypeLabels"
        @update:filterType="(v: number | '') => filterType = v"
        @update:filterText="(v: string) => filterText = v"
        @update:filterDate="(v: string) => filterDate = v"
      />

      <!-- Loading / Error -->
      <div v-if="loading" class="text-gray-600">Audit logs laden…</div>
      <div v-else-if="error" class="text-red-600">{{ error }}</div>

      <!-- Table -->
      <table v-else class="w-full border border-gray-200">
        <thead class="bg-gray-100">
          <tr>
            <th class="p-2 text-left border-b">Datum</th>
            <th class="p-2 text-left border-b">Type</th>
            <th class="p-2 text-left border-b">Details</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="audit in paginatedAudits" :key="audit.id" class="border-t">
            <td class="p-2">{{ new Date(audit.createdAt).toLocaleString() }}</td>
            <td class="p-2">{{ auditTypeLabels[audit.typeEnum] }}</td>
            <td class="p-2">{{ audit.details }}</td>
          </tr>
        </tbody>
      </table>

      <!-- Pagination -->
      <div v-if="totalPages > 1" class="flex justify-center mt-4 space-x-2">
        <button
          class="px-3 py-1 border rounded"
          :disabled="currentPage === 1"
          @click="goToPage(currentPage - 1)"
        >
          Vorige
        </button>
        <span class="px-2 py-1">
          Pagina {{ currentPage }} van {{ totalPages }}
        </span>
        <button
          class="px-3 py-1 border rounded"
          :disabled="currentPage === totalPages"
          @click="goToPage(currentPage + 1)"
        >
          Volgende
        </button>
      </div>
    </section>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import Header from '@/components/Header.vue'
import AuditFilters from '@/components/Admin/AuditFilter.vue'
import { useAudits } from '@/components/composeables/useAudits'

import type { User } from '@/types/user'
import type { Role } from '@/types/role'

// Current user
const currentUser = ref<User>(JSON.parse(localStorage.getItem('user') ?? '{}'))

// Rollen mapping
const roles: Role[] = [
  { Id: 1, Name: 'Patient', Description: '', Code: 'PAT' },
  { Id: 2, Name: 'Huisarts', Description: '', Code: 'GP' },
  { Id: 3, Name: 'Specialist', Description: '', Code: 'SPEC' },
  { Id: 4, Name: 'Administration', Description: '', Code: 'ADT' },
  { Id: 5, Name: 'Admin', Description: '', Code: 'ADM' }
]
const roleById: Record<number, Role> = {}
roles.forEach(r => (roleById[r.Id] = r))

// Composable
const {
  loading,
  error,
  filterType,
  filterText,
  filterDate,
  paginatedAudits,
  totalPages,
  currentPage,
  goToPage,
  auditTypeLabels
} = useAudits()
</script>

<style scoped>
table th, table td {
  text-align: left;
}
</style>
