<template>
  <div class="min-h-screen flex justify-center items-start px-4 pt-16">
    <div class="w-full max-w-4xl bg-white rounded-3xl shadow-xl p-6 md:p-10">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold">Declaratieoverzicht</h1>

        <button type="button"
                @click="goBack"
                class="px-4 py-2 bg-red-900 text-white text-sm font-semibold rounded-lg hover:bg-red-800 transition-colors marginButton">
          Terug naar dashboard
        </button>
      </div>

      <div v-if="loading" class="text-gray-600 mb-4">
        Declaraties laden...
      </div>

      <div v-if="error"
           class="bg-red-100 border border-red-300 text-red-800 px-4 py-3 rounded-lg mb-4">
        {{ error }}
      </div>

      <table v-if="!loading && !error && declarations.length > 0"
             class="min-w-full border border-gray-200 rounded-lg overflow-hidden text-sm">
        <thead class="bg-gray-100">
          <tr>
            <th class="px-4 py-2 text-left">Declaratie-Id</th>
            <th class="px-4 py-2 text-left">Patiënt</th>
            <th class="px-4 py-2 text-left">Verzekeraar</th>
            <th class="px-4 py-2 text-left">Aangemaakt op</th>
            <th class="px-4 py-2 text-left">Ingediend op</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="declaration in declarations"
              :key="declaration.id"
              @click="selectDeclaration(declaration)"
              :class="[
              'border-t border-gray-200 cursor-pointer',
              selectedDeclaration && selectedDeclaration.id === declaration.id
                ? 'bg-red-50'
                : 'hover:bg-gray-50'
            ]">
            <td class="px-4 py-2">{{ declaration.id }}</td>
            <td class="px-4 py-2">
              {{ declaration.patientFirstName }} {{ declaration.patientLastName }}
            </td>
            <td class="px-4 py-2">
              {{ declaration.insurer ?? 'Onbekend' }}
            </td>
            <td class="px-4 py-2">
              {{ formatDate(declaration.createdAt) }}
            </td>
            <td class="px-4 py-2">
              {{
                declaration.submittedAt
                  ? formatDate(declaration.submittedAt)
                  : 'Nog niet ingediend'
              }}
            </td>
          </tr>
        </tbody>
      </table>

      <div v-else-if="!loading && !error" class="text-gray-600">
        Geen declaraties gevonden.
      </div>

      <div v-if="selectedDeclaration"
           class="mt-8 border-t border-gray-200 pt-6">
        <h2 class="text-lg font-semibold mb-2">Details</h2>
        <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-1 text-sm">
          <p>
            <span class="font-semibold">Declaratie-Id:</span>
            {{ selectedDeclaration.id }}
          </p>
          <p>
            <span class="font-semibold">Patiënt:</span>
            {{ selectedDeclaration.patientFirstName }}
            {{ selectedDeclaration.patientLastName }}
          </p>
          <p>
            <span class="font-semibold">Patiënt-email:</span>
            {{ selectedDeclaration.patientEmail }}
          </p>
          <p>
            <span class="font-semibold">Specialist:</span>
            {{ selectedDeclaration.specialistFirstName }}
            {{ selectedDeclaration.specialistLastName }}
          </p>
          <p>
            <span class="font-semibold">Verzekeraar:</span>
            {{ selectedDeclaration.insurer ?? 'Onbekend' }}
          </p>
          <p>
            <span class="font-semibold">Aangemaakt op:</span>
            {{ formatDate(selectedDeclaration.createdAt) }}
          </p>
          <p>
            <span class="font-semibold">Ingediend op:</span>
            {{
              selectedDeclaration.submittedAt
                ? formatDate(selectedDeclaration.submittedAt)
                : 'Nog niet ingediend'
            }}
          </p>
        </div>

        <h3 class="text-md font-semibold mt-6 mb-2">
          Declaraties per deelbehandeling
        </h3>

        <table v-if="selectedDeclaration.lines.length > 0"
               class="min-w-full border border-gray-200 rounded-lg overflow-hidden text-sm">
          <thead class="bg-gray-100">
            <tr>
              <th class="px-4 py-2 text-left">Code</th>
              <th class="px-4 py-2 text-left">Omschrijving</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="line in selectedDeclaration.lines"
                :key="line.id"
                class="border-t border-gray-200">
              <td class="px-4 py-2">
                {{ line.treatmentId }}
              </td>
              <td class="px-4 py-2">
                {{ line.description }}
              </td>
            </tr>
          </tbody>
        </table>

        <div v-else class="text-gray-500 text-sm mt-2">
          Geen deelbehandelingen gevonden.
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { onMounted, ref } from 'vue'
  import { useRouter } from 'vue-router'
  import axios from 'axios'

  interface DeclarationLine {
    id: number
    treatmentId: number
    declarationId: number
    description: string
  }

  interface Declaration {
    id: number
    patientId: number
    patientFirstName: string
    patientLastName: string
    patientEmail: string
    specialistId: number
    specialistFirstName: string
    specialistLastName: string
    insurerId: number
    insurer: string
    createdAt: string
    submittedAt: string | null
    lines: DeclarationLine[]
  }

  const router = useRouter()
  const declarations = ref<Declaration[]>([])
  const selectedDeclaration = ref<Declaration | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  function goBack() {
    router.push('/dashboard')
  }

  function selectDeclaration(declaration: Declaration) {
    selectedDeclaration.value = declaration
  }

  function formatDate(value: string) {
    const date = new Date(value)
    return date.toLocaleDateString('nl-NL')
  }

  onMounted(async () => {
    loading.value = true
    error.value = null

    try {
      const res = await axios.get<Declaration[]>('http://localhost:8080/declarations')
      declarations.value = res.data
    } catch (err: any) {
      console.error(err)
      error.value = 'Kon declaraties niet ophalen.'
    } finally {
      loading.value = false
    }
  })
</script>
