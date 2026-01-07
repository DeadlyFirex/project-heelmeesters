<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header v-if="user " title="Admin" :roles="user.roles ?? []" />

    <main class="p-6">

      <ButtonBack class="float-right !mb-2.5"
                  @click="router.push('/admin/dashboard')">
      </ButtonBack>


      <table class="w-full bg-white border border-gray-200">
        <thead class="bg-gray-100">
          <tr>
            <th class="px-4 py-2 text-left">Datum</th>
            <th class="px-4 py-2 text-left">Actietype</th>
            <th class="px-4 py-2 text-left">Omschrijving</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="audit in audits"
              :key="audit.id"
              class="border-t">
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
  import { useRouter } from 'vue-router'
  import Header from '@/components/Header.vue'
  import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue'
  import ButtonBack from '@/components/Buttons/ButtonBack.vue'
  import { useAudit } from '@/components/composeables/UseAudit'
  import { onMounted } from 'vue'

  onMounted(() => {
    fetchAudits()
  })

  const router = useRouter()
  const { audits, fetchAudits, formatDate, formatAuditType } = useAudit()
  const user = JSON.parse(localStorage.getItem("user") ?? "{}")
</script>
