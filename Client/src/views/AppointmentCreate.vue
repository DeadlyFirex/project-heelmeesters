<script lang="ts" setup>
  import Button from '@/components/Buttons/Button.vue';
  import ButtonBack from '@/components/Buttons/ButtonBack.vue';
  import DaySlot from '@/components/DaySlot.vue';
  import Header from '@/components/Header.vue';
  import Select from '@/components/Inputs/Select.vue';

  import { useAppointmentCreate } from '@/components/composeables/UseAppointmentCreate';

  const {
    creationStep,
    referrals,
    selectedReferralId,
    specialists,
    selectedSpecialistId,
    specialism,
    specialismId,
    newAppointment,
    duration,
    weekDates,
    selectedMonth,
    selectedYear,
    now,
    maxDate,
    getScheduleForDate,
    setSpecialist,
    nextWeek,
    prevWeek,
    canGoNextWeek,
    canGoPrevWeek,
    showTimeSlots,
    handleSlotSelect,
    submitAppointment
    } = useAppointmentCreate()
</script>

<template>
  <Header title="Patiënt"  role="patient"></Header>

  <main class="flex w-screen">
    <div v-if="creationStep == 1" class="w-full flex items-center justify-center h-full pt-34">
      <ButtonBack></ButtonBack>

      <div class="w-full max-w-md flex flex-col gap-4">
        <label for="Referral" class="text-gray-700 font-medium">Selecteer een doorverwijzing voor uw afspraak</label>
        <Select id="Referral" :data="referrals" v-model="selectedReferralId" noLabel></Select>

        <Button
          :disabled="!selectedReferralId"
          @click="creationStep++; setSpecialist(specialismId)"
          class="w-full max-w-xs mx-auto py-3 bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors disabled:opacity-40 disabled:cursor-not-allowed">
            Volgende
        </Button>
      </div>
    </div>

    <div v-if="creationStep == 2" class="w-full flex items-center justify-center h-full pt-34">
      <Button
        @click="creationStep--"
        class="absolute top-29 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm">
          Terug
      </Button>

      <div class="w-full max-w-md flex flex-col gap-4">
        <label for="Specialist" class="text-gray-700 font-medium">Selecteer een specialist voor uw afspraak | {{ specialism.name }}</label>
        <Select id="Specialist" :data="specialists" v-model="selectedSpecialistId" noLabel></Select>

        <Button
          :disabled="!selectedSpecialistId"
          @click="showTimeSlots()"
          class="w-full max-w-xs mx-auto py-3 bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors disabled:opacity-40 disabled:cursor-not-allowed">
            Volgende
        </Button>
      </div>
    </div>

    <div v-if="creationStep == 3" class="flex flex-col items-center w-full py-6 gap-6">
      <Button
        @click="creationStep--"
        class="absolute top-29 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm">
          Terug
      </Button>

      <div class="flex items-center gap-4 mb-4 bg-red-50 rounded-lg p-3 shadow-sm">
        <Button 
          class="py-1 px-3 bg-[#8B0000] text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed" 
          :disabled="!canGoPrevWeek" 
          @click="prevWeek()">
            Vorige week
        </Button>

        <p class="text-red-900 font-semibold text-center">{{ selectedMonth }} / {{ selectedYear }}</p>

        <Button 
          class="py-1 px-3 bg-[#8B0000] text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed" 
          :disabled="!canGoNextWeek"  
          @click="nextWeek()">
            Volgende week
        </Button>
      </div>

      <div class="bg-white p-6 rounded-lg shadow-inner max-h-[80vh] overflow-y-auto w-full max-w-6xl mx-auto">
        <div class="grid grid-cols-5 gap-3">
          <DaySlot
            v-for="day in weekDates"
            :key="day.toISOString()"
            :date="day"
            :minDate="now"
            :maxDate="maxDate"
            :schedule="getScheduleForDate(day)"
            :duration="duration"
            @select="(slot) => { handleSlotSelect(slot)}"
          ></DaySlot>
        </div>
      </div>
    </div>

    <div v-if="creationStep == 4" class="w-full flex flex-col items-center gap-4 py-6">
      <Button
        @click="creationStep--"
        class="absolute top-29 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm">
          Terug
      </Button>

      <div class="w-full flex items-center justify-center h-full pt-34">
        <div class="w-full max-w-lg flex flex-col gap-6 bg-red-50 rounded-xl p-6 shadow-md">

          <div>
            <p class="font-black text-xl">De afspraak is voor</p>
            <p class="text-m">
              {{ referrals.find(r => r.id === selectedReferralId)?.value ?? 'Er is nog geen behandeling gekozen' }}
            </p>
          </div>

          <div>
            <p class="font-black text-xl">Uw specialist</p>
            <p class="text-m">
              {{ specialists.find(s => s.id === selectedSpecialistId)?.value ?? 'Er is nog geen specialist gekozen' }}
            </p>
          </div>

          <div>
            <p class="font-black text-xl">Uw datum</p>
            <p class="text-m">
              {{ newAppointment?.startTime ? newAppointment?.startTime.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric'}) : 'Nog niet gekozen'}}
            </p>
          </div>

          <div>
            <p class="font-black text-xl">Uw tijd</p>

            <p v-if="newAppointment?.startTime" class="text-m">
              {{ newAppointment?.startTime.toLocaleTimeString('nl-NL', { hour:'2-digit', minute:'2-digit' }) }}
              -
              {{ newAppointment?.endTime.toLocaleTimeString('nl-NL', { hour:'2-digit', minute:'2-digit' }) }}
            </p>

            <p v-else class="text-m">Nog niet gekozen</p>
          </div>

          <form @submit.prevent="submitAppointment" class="pt-4">
            <Button
              type="submit"
              class="w-full py-4 text-lg bg-green-600 hover:bg-green-500 text-white font-extrabold rounded-xl transition-colors">
                Bevestig afspraak
            </Button>
          </form>
        </div>
      </div>
    </div>
  </main>
</template>
