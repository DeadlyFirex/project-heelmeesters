<script setup lang="ts">
  import type { Audit } from '@/types/audit'

  defineProps<{
    audits: Audit[],
    sortKey: string,
    sortOrder: 'asc' | 'desc',
    formatDate: (date: string) => string,
    formatAuditType: (type: number) => string
  }>()
  defineEmits(['sort'])
</script>

<template>
  <div class="overflow-x-auto border border-gray-200 rounded-lg">
    <table class="w-full bg-white border-collapse">
      <thead class="bg-gray-100">
        <tr>
          <th @click="$emit('sort', 'createdAt')"
              class="px-4 py-3 text-left cursor-pointer hover:bg-gray-200 transition text-sm font-semibold text-gray-700">
            Datum
            <span class="ml-1 text-xs">
              {{ sortKey === 'createdAt' ? (sortOrder === 'asc' ? '▲' : '▼') : '' }}
            </span>
          </th>

          <th @click="$emit('sort', 'typeEnum')"
              class="px-4 py-3 text-left cursor-pointer hover:bg-gray-200 transition text-sm font-semibold text-gray-700">
            Actietype
            <span class="ml-1 text-xs">
              {{ sortKey === 'typeEnum' ? (sortOrder === 'asc' ? '▲' : '▼') : '' }}
            </span>
          </th>

          <th class="px-4 py-3 text-left text-sm font-semibold text-gray-700">
            Omschrijving
          </th>
        </tr>
      </thead>

      <tbody class="divide-y divide-gray-200">
        <tr v-for="audit in audits" :key="audit.id" class="hover:bg-gray-50 transition">
          <td class="px-4 py-3 text-sm text-gray-600">
            {{ formatDate(audit.createdAt) }}
          </td>
          <td class="px-4 py-3 text-sm font-medium text-gray-900">
            {{ formatAuditType(audit.typeEnum) }}
          </td>
          <td class="px-4 py-3 text-sm text-gray-600">
            {{ audit.details }}
          </td>
        </tr>

        <tr v-if="audits.length === 0">
          <td colspan="3" class="px-4 py-8 text-center text-gray-500 italic">
            Geen auditlogs gevonden...
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
