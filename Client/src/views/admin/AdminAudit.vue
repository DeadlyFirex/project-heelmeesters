<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header v-if="user" title="Admin" :roles="user.roles ?? []" />

    <main class="p-6">
      <ButtonBack class="float-right !mb-2.5"
                  @click="router.push('/admin/dashboard')" />

      <AuditFilters v-model:searchQuery="searchQuery"
                    v-model:selectedType="selectedType"
                    :uniqueTypes="uniqueTypes"
                    :formatAuditType="formatAuditType" />

      <AuditTable :audits="filteredAndSortedAudits"
                  :sortKey="sortKey"
                  :sortOrder="sortOrder"
                  @sort="toggleSort"
                  :formatDate="formatDate"
                  :formatAuditType="formatAuditType" />
    </main>
  </div>
</template>

<script setup lang="ts">
  import { ref, computed, onMounted } from 'vue'
  import { useRouter } from 'vue-router'
  import Header from '@/components/Header.vue'
  import ButtonBack from '@/components/Buttons/ButtonBack.vue'
  import { useAudit } from '@/components/composeables/UseAudit'
  import AuditFilters from '@/components/AuditFilters.vue'
  import AuditTable from '@/components/AuditTable.vue'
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
