<template>
  <div class="overflow-x-auto border rounded-lg shadow-sm mt-4">
    <table class="min-w-full table-auto divide-y divide-gray-200">
      <thead class="bg-gray-100 sticky top-0">
        <tr>
          <th class="px-4 py-2 text-left">ID</th>
          <th class="px-4 py-2 text-left">Email</th>
          <th class="px-4 py-2 text-left">Rollen</th>
          <th class="px-4 py-2 text-left">Status</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="user in employees" :key="user.id" class="hover:bg-gray-50">
          <td class="px-4 py-2">{{ user.id }}</td>
          <td class="px-4 py-2">{{ user.email }}</td>
          <td class="px-4 py-2">
            <span v-for="roleId in user.roles" :key="roleId" class="inline-block bg-gray-200 px-2 py-1 rounded mr-1 text-sm">
              {{ roleById[roleId]?.Name ?? roleId }}
            </span>
          </td>
          <!--
          <td class="px-4 py-2">
            <button
              @click="$emit('toggle-active', user)"
              :class="user.active ? 'bg-red-500 hover:bg-red-600' : 'bg-green-500 hover:bg-green-600'"
              class="text-white px-3 py-1 rounded text-sm"
            >
              {{ user.active ? 'Deactiveren' : 'Activeren' }}
            </button>
          </td>
          -->

        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup lang="ts">
import type { User } from '@/types/user'
import type { Role } from '@/types/role'

defineProps<{
  employees: User[]
  roleById: Record<number, Role>
}>()

defineEmits<{
  (e: 'toggle-active', user: User & { active?: boolean }): void
}>()
</script>
