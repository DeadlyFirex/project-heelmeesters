<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <Header>

      </Header>

    <main class="p-6">
      <h2 class="text-xl font-semibold mb-4">
        Auditlogboek
      </h2>

      <button type="button"
              class="inline-block w-fit px-6 py-2 bg-white !text-black border border-black rounded-xl font-semibold transition-all hover:bg-[#7f1d1d] hover:!text-white hover:ring-4 hover:ring-black/10 float-right"
              @click="router.push('/admin/AdminDashboard')">
        Ga terug
      </button>


      <table class="min-w-full bg-white border border-gray-200">
        <thead class="bg-gray-100">
          <tr>
            <th class="px-4 py-2 border">Gebruiker ID</th>
            <th class="px-4 py-2 border">Tijdstip</th>
            <th class="px-4 py-2 border">Omschrijving</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="audit in audits" :key="audit.id">
            <td class="px-4 py-2 border text-center">
              {{ audit.userId }}
            </td>
            <td class="px-4 py-2 border">
              {{ formatDate(audit.createdAt) }}
            </td>
            <td class="px-4 py-2 border">
              {{ audit.details }}
            </td>
          </tr>

          <tr v-if="audits.length === 0">
            <td colspan="3" class="px-4 py-4 text-center text-gray-500">
              Geen auditlogs gevonden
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
  import { useAudit } from '@/components/composeables/UseAudit'

  const router = useRouter()
  const { audits, formatDate } = useAudit()
</script>
