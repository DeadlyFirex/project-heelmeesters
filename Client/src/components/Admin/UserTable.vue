<template>
  <div class="overflow-x-auto border border-gray-200 rounded-lg shadow-sm w-full">
    <table class="min-w-full table-auto divide-y divide-gray-200">
      <thead class="bg-gray-100 sticky top-0">
        <tr>
          <th
            @click="$emit('sort', 'id')"
            class="px-4 py-3 text-left text-sm font-medium text-gray-700 cursor-pointer select-none"
          >
            ID
          </th>

          <th
            @click="$emit('sort', 'email')"
            class="px-4 py-3 text-left text-sm font-medium text-gray-700 cursor-pointer select-none"
          >
            Email
          </th>

          <th class="px-4 py-3 text-left text-sm font-medium text-gray-700">
            Rollen
          </th>

          <th class="px-4 py-3 text-left text-sm font-medium text-gray-700">
            Nieuwe rol toevoegen
          </th>
        </tr>
      </thead>

      <tbody class="bg-white divide-y divide-gray-200">
        <tr
          v-for="user in users"
          :key="user.id"
          class="hover:bg-gray-50 transition-colors"
        >
          <td class="px-4 py-3 text-sm text-gray-700">
            {{ user.id }}
          </td>

          <td class="px-4 py-3 text-sm text-gray-700">
            {{ user.email }}
          </td>

          <!-- Rollen -->
          <td class="px-4 py-3 text-sm text-gray-700">
            <div class="flex flex-wrap gap-1">
              <span
                v-for="roleId in user.roles"
                :key="roleId"
                class="inline-flex items-center bg-green-500 text-white text-sm font-medium px-3 py-1 rounded-full gap-2"
              >
                {{ roleById[roleId]?.Name ?? roleId }}
                <button
                  @click="$emit('remove-role', user.id, roleId)"
                  class="bg-green-700 hover:bg-red-600 w-5 h-5 rounded-full flex items-center justify-center text-xs font-bold"
                  title="Verwijder rol"
                >
                  ×
                </button>
              </span>
            </div>
          </td>

          <!-- Nieuwe rol -->
          <td class="px-4 py-3 text-sm text-gray-700">
            <div class="flex gap-2 items-center">
              <select
                v-model="newRoles[user.id]"
                class="border border-gray-300 rounded px-2 py-1 text-sm focus:outline-none focus:ring-2 focus:ring-blue-400"
              >
                <option disabled value="">Rol kiezen</option>
                <option
                v-for="role in availableRolesForUser(user.id)"
                :key="role.Id"
                :value="role.Id"
              >
                  {{ role.Name }}
                </option>
              </select>

              <button
                @click="$emit('add-role', user.id)"
                class="bg-blue-500 text-white px-3 py-1 rounded hover:bg-blue-600 transition-colors text-sm"
              >
                Toevoegen
              </button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup lang="ts">
import type { User } from '@/types/user'
import type { Role } from '@/types/role'

defineProps<{
  users: User[]
  roles: Role[]
  roleById: Record<number, Role>
  newRoles: Record<number, number | null>
  availableRolesForUser: (userId: number) => Role[] // ✅ prop toevoegen
}>()

defineEmits<{
  (e: 'add-role', userId: number): void
  (e: 'remove-role', userId: number, roleId: number): void
  (e: 'sort', key: keyof User): void
}>()
</script>
