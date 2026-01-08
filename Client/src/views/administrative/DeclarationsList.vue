<template>
  <div class="min-h-screen bg-gray-50 flex flex-col font-sans">
    <Header title="Administratie" />

    <div class="p-6">
      <div class="flex justify-between items-center mb-6">

        <h1 class="text-2xl font-bold text-gray-800 text-right">Declaraties</h1>

        <button type="button"
                class="inline-block w-fit px-6 py-2 bg-white !text-black border border-black rounded-xl font-semibold transition-all hover:bg-[#7f1d1d] hover:!text-white hover:ring-4 hover:ring-black/10"
                @click="router.push('/administrative/dashboard')">
          Ga terug
        </button>

      </div>


      <p v-if="isLoading" class="text-gray-600 italic">Declaraties worden geladen…</p>
      <p v-if="error" class="text-red-600 font-medium mb-4">{{ error }}</p>

      <div v-if="!isLoading && !error && declarations.length" class="overflow-hidden bg-white rounded-lg shadow-sm border border-gray-200">
        <table class="w-full border-collapse text-left">
          <thead>
            <tr class="bg-gray-50 border-bottom border-gray-200">
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600 text-center">DeclarationId</th>
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600 text-center">Patiënt</th>
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600 text-center">Geboortedatum</th>
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600 text-center">Email</th>
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600 text-center">Afspraak</th>
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600 text-center">Specialist</th>
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600 text-center">Verzekeraar</th>
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600 text-center">Aangemaakt</th>
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600 text-center">Status</th>
              <th class="p-3 text-xs font-semibold uppercase tracking-wider text-gray-600  text-center">Actie</th>
            </tr>
          </thead>

          <tbody class="divide-y divide-gray-200">
            <tr v-for="d in declarations" :key="d.id" class="hover:bg-gray-50 transition-colors text-sm align-top">
              <td class="p-3 text-gray-500  text-center">{{ d.id }}</td>
              <td>{{ patient[d.patientId]?.firstName }} {{ patient[d.patientId]?.lastName }}</td>
              <td>{{ formatDate(patient[d.patientId]?.dateOfBirth ?? null) }}</td>
              <td>{{ patient[d.patientId]?.email }}</td>

              <td class="p-3 text-gray-600 text-center">
                <div>
                  {{ formatDateTime(appointments?.[d.appointmentId]?.startTime) }}
                </div>
                <div v-if="declarationLines?.[d.id]?.length"" class="text-xs text-gray-400 mt-1">
                  <div v-for="line in declarationLines?.[d.id] ?? []" :key="line.id">>
                    Behandeling: {{ treatments[line.treatmentId]?.description ?? '-' }}
                  </div>
                </div>
              </td>

              <td>{{ specialist[d.specialistId]?.firstName }} {{ specialist[d.specialistId]?.lastName }}</td>

              <td>
                <div>{{ insurers[d.insurerId]?.name }}</div>
                <div class="text-xs">{{ insurers[d.insurerId]?.phoneNumber }}</div>
                <div class="text-xs">{{ insurers[d.insurerId]?.email }}</div>
              </td>

              <td class="p-3 text-gray-600 text-center">{{ formatDateTime(d.createdAt) }}</td>
              <td class="p-3 text-center">
                <span class="inline-block px-3 py-1 rounded-full text-[10px] font-bold uppercase tracking-wide whitespace-nowrap"
                      :class="d.submittedAt ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'">
                  {{ d.submittedAt ? 'Ingediend' : 'Niet ingediend' }}
                </span>
              </td>

              <td class="p-3 text-center">
                <ButtonNavigation v-if="!d.submittedAt"
                                  @click="submitDeclaration(d.id)">
                  Versturen
                </ButtonNavigation>
              </td>

            </tr>
          </tbody>
        </table>
      </div>

      <p v-if="!isLoading && !error && !declarations.length" class="text-gray-500 mt-4">
        Er zijn nog geen declaraties gevonden.
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { useRouter } from 'vue-router'
  import Header from '@/components/Header.vue'
  import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue'
  import { useDeclaration } from '@/components/composeables/UseDeclarations.ts'

  const router = useRouter()

  const {
    declarations,
    declarationLines,
    appointments,
    treatments,
    patient,
    specialist,
    insurers,
    isLoading,
    error,
    submitDeclaration,
    formatDate,
    formatDateTime
  } = useDeclaration()

</script>

<style scoped>

  td {
    text-align:center;
  }
</style>
