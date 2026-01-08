<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header v-if="user " title="Admin" :roles="user.roles ?? []" />

    <main class="p-6">
      <ButtonBack class="float-right !mb-2.5" @click="router.push('/admin/dashboard')" />

        <div class="bg-white p-4 rounded-t-lg border border-gray-200 flex flex-wrap gap-4 w-[30vw]">
          <div class="flex-1 min-w-[200px]">
            <input v-model="searchQuery"
                   type="text"
                   placeholder="Zoek in omschrijving..."
                   class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500" />
          </div>

          <div class="w-48">
            <select v-model="selectedType" class="w-full px-3 py-2 border rounded-md focus:outline-none">
              <option value="">Alle Actietypes</option>
              <option v-for="type in uniqueTypes" :key="type" :value="type">
                {{ formatAuditType(type) }}
              </option>
            </select>
          </div>
        </div>

        <table class="w-full bg-white border border-gray-200">
          <thead class="bg-gray-100">
            <tr>
              <th @click="toggleSort('createdAt')" class="px-4 py-2 text-left cursor-pointer hover:bg-gray-200 transition">
                Datum {{ sortKey === 'createdAt' ? (sortOrder === 'asc' ? '▲' : '▼') : '' }}
              </th>
              <th @click="toggleSort('typeEnum')" class="px-4 py-2 text-left cursor-pointer hover:bg-gray-200 transition">
                Actietype {{ sortKey === 'typeEnum' ? (sortOrder === 'asc' ? '▲' : '▼') : '' }}
              </th>
              <th class="px-4 py-2 text-left">Omschrijving</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="audit in filteredAndSortedAudits" :key="audit.id" class="border-t hover:bg-gray-50">
              <td class="px-4 py-2">{{ formatDate(audit.createdAt) }}</td>
              <td class="px-4 py-2 font-medium">
                {{ formatAuditType(audit.typeEnum) }}
              </td>
              <td class="px-4 py-2">
                {{ audit.details }}
              </td>
            </tr>
          </tbody>
        </table>
    </main>
  </div>
</template>

<script setup lang="ts">
  import { ref, computed, onMounted } from 'vue'
  import { useRouter } from 'vue-router'
  import Header from '@/components/Header.vue'
  import ButtonBack from '@/components/Buttons/ButtonBack.vue'
  import { useAudit } from '@/components/composeables/UseAudit'
  import type { Audit } from '@/types/audit'

  const router = useRouter()
  const { audits, fetchAudits, formatDate, formatAuditType } = useAudit()
  const user = JSON.parse(localStorage.getItem("user") ?? "{}")
  const searchQuery = ref('')
  const selectedType = ref<number | ''>('')
  const sortKey = ref<keyof Audit>('createdAt')
  const sortOrder = ref<'asc' | 'desc'>('desc')

  onMounted(() => {
    fetchAudits()
  })

  const uniqueTypes = computed(() => {
    const types = (audits.value as Audit[]).map(a => a.typeEnum)
    return [...new Set(types)]
  })

  const filteredAndSortedAudits = computed(() => {
    let result = [...(audits.value as Audit[])]

    if (searchQuery.value) {
      const query = searchQuery.value.toLowerCase()
      result = result.filter(audit =>
        audit.details.toLowerCase().includes(query) ||
        formatAuditType(audit.typeEnum).toLowerCase().includes(query)
      )
    }

    if (selectedType.value) {
      result = result.filter(audit => audit.typeEnum === selectedType.value)
    }

    result.sort((a, b) => {
      let modifier = sortOrder.value === 'asc' ? 1 : -1
      if (a[sortKey.value] < b[sortKey.value]) return -1 * modifier
      if (a[sortKey.value] > b[sortKey.value]) return 1 * modifier
      return 0
    })

    return result
  })

  const toggleSort = (key: keyof Audit) => {
    if (sortKey.value === key) {
      sortOrder.value = sortOrder.value === 'asc' ? 'desc' : 'asc'
    } else {
      sortKey.value = key
      sortOrder.value = 'asc'
    }
  }
</script>
