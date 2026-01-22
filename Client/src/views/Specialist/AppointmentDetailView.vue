<template>
  <Header title="Afspraak afronden" />

  <div class="w-full mx-auto p-5">
    <div class="mb-3 flex justify-start">
      <button
        @click="goBack"
        class="px-3.5 py-2 bg-gray-100 text-gray-800 border border-gray-300 rounded-md font-semibold
               transition hover:bg-gray-200 active:translate-y-px"
      >
        ← Terug
      </button>
    </div>

    <div v-if="loading" class="py-10 text-center text-gray-500 text-lg">
      Afspraak laden...
    </div>

    <div v-else-if="!appointment" class="py-10 text-center text-gray-500 text-lg">
      Afspraak niet gevonden.
    </div>

    <div v-else class="grid gap-8 justify-items-center ">
      <div
        class="bg-white border rounded-lg p-8 shadow transition"
        :class="isCompleted
          ? 'border-green-400 shadow-green-300/40'
          : 'border-gray-300 shadow-sm'"
      >
        <div class="flex items-center gap-2 mb-4">
          <span class="font-bold text-gray-800">Afgerond:</span>
          <span
            class="px-3 py-1 rounded-full text-sm font-bold border"
            :class="isCompleted
              ? 'bg-green-100 text-green-800 border-green-400'
              : 'bg-gray-100 text-gray-700 border-gray-300'"
          >
            {{ isCompleted ? 'Ja' : 'Nee' }}
          </span>
        </div>

        <section class="mb-6">
          <h2 class="text-xl font-semibold border-b-2 border-emerald-500 pb-2 mb-4">
            Patiënt Informatie
          </h2>

          <div class="flex justify-between py-2 border-b border-gray-200">
            <span class="font-semibold text-gray-600 min-w-[150px]">Naam:</span>
            <span class="text-gray-800 text-right">
              {{ appointment.patient
                ? `${appointment.patient.firstName} ${appointment.patient.lastName}`
                : 'Onbekend'
              }}
            </span>
          </div>
        </section>

        <section class="mb-6">
          <h2 class="text-xl font-semibold border-b-2 border-emerald-500 pb-2 mb-4">
            Afspraak Informatie
          </h2>

          <div class="space-y-2">
            <div class="flex justify-between border-b py-2">
              <span class="font-semibold text-gray-600 min-w-[150px]">Behandeling:</span>
              <span class="text-right">
                {{ appointment.referral?.treatment?.description ?? 'Geen behandeling beschikbaar' }}
              </span>
            </div>

            <div class="flex justify-between border-b py-2">
              <span class="font-semibold text-gray-600 min-w-[150px]">Datum:</span>
              <span>{{ formatDate(appointment.startTime) }}</span>
            </div>

            <div class="flex justify-between border-b py-2">
              <span class="font-semibold text-gray-600 min-w-[150px]">Starttijd:</span>
              <span>{{ formatTime(appointment.startTime) }}</span>
            </div>

            <div class="flex justify-between py-2">
              <span class="font-semibold text-gray-600 min-w-[150px]">Eindtijd:</span>
              <span>{{ formatTime(appointment.endTime) }}</span>
            </div>

            <div
              v-if="appointment.remark"
              class="flex justify-between py-2 border-t"
            >
              <span class="font-semibold text-gray-600 min-w-[150px]">Opmerking:</span>
              <span class="text-right">{{ appointment.remark }}</span>
            </div>
          </div>
        </section>

        <section>
          <h2 class="text-xl font-semibold border-b-2 border-emerald-500 pb-2 mb-4">
            Afspraakafronddetails
          </h2>

          <label for="result" class="block font-semibold mb-2">
            Resultaat / Notities
          </label>

          <textarea
            id="result"
            v-model="completeForm.result"
            rows="6"
            :disabled="isCompleted"
            class="w-full p-3 border rounded resize-y transition
                   focus:outline-none focus:ring-2 focus:ring-emerald-400"
            :class="isCompleted
              ? 'bg-gray-100 text-gray-400 cursor-not-allowed'
              : 'border-gray-300'"
            placeholder="Voer hier uw notities in over de afspraak..."
          />

          <p
            v-if="resultError"
            class="mt-4 p-3 bg-red-50 text-red-700 border-l-4 border-red-600 rounded"
          >
            {{ resultError }}
          </p>

          <p
            v-if="successMessage"
            class="mt-4 p-3 bg-green-50 text-green-700 border-l-4 border-green-600 rounded"
          >
            {{ successMessage }}
          </p>
        </section>
      </div>

      <div class="flex justify-end gap-4 p-5 bg-gray-50 rounded-lg">
        <button
          @click="completeAppointment"
          :disabled="isSubmitting || isCompleted || !completeForm.result.trim()"
          class="px-6 py-3 rounded font-semibold text-white transition
                 focus:outline-none focus:ring-2 focus:ring-emerald-400
                 disabled:opacity-60 disabled:cursor-not-allowed"
          :class="isCompleted
            ? 'bg-gray-300 text-gray-600'
            : 'bg-emerald-500 hover:bg-emerald-600 hover:-translate-y-0.5 hover:shadow-lg'"
        >
          {{ isCompleted
            ? 'Afgerond'
            : isSubmitting
              ? 'Bezig met afronden...'
              : 'Afronden'
          }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useAppointmentDetail } from '@/components/composeables/UseAppointmentDetail';
import Header from '@/components/Header.vue'

const {
  appointment,
  loading,
  isSubmitting,
  isCompleted,
  completeForm,
  resultError,
  successMessage,
  formatDate,
  formatTime,
  goBack,
  completeAppointment
} = useAppointmentDetail()

</script>