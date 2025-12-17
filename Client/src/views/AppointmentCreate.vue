<script lang="ts" setup>
  import Button from '@/components/Buttons/Button.vue';
  import ButtonBack from '@/components/Buttons/ButtonBack.vue';
  import DaySlot from '@/components/DaySlot.vue';
  import Header from '@/components/Header.vue';
  import ButtonNext from '@/components/Buttons/ButtonNext.vue';
  import AppointmentSelect from '@/components/Inputs/AppointmentSelect.vue';
  import AppointmentFormContainer from '@/components/AppointmentFormContainer.vue';
  import AppointmentFormItem from '@/components/AppointmentFormItem.vue';

  import { useAppointmentCreate } from '@/components/composeables/UseAppointmentCreate';

  const {
    creationStep,
    validReferrals,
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
    <!-- Select referral for appointment -->
    <AppointmentFormContainer v-if="creationStep == 1">
      <ButtonBack @click="$router.go(-1)"></ButtonBack>

      <AppointmentSelect 
        id="Referral" 
        :data="validReferrals" 
        v-model="selectedReferralId" 
        label="Selecteer een doorverwijzing voor uw afspraak">
          <ButtonNext :disabled="!selectedReferralId" @click="creationStep++; setSpecialist(specialismId)"></ButtonNext>
      </AppointmentSelect>
    </AppointmentFormContainer>

    <!-- Select specialist for appointment -->
    <AppointmentFormContainer v-if="creationStep == 2">
      <ButtonBack @click="creationStep--"></ButtonBack>

      <AppointmentSelect 
        id="Specialist" 
        :data="specialists" 
        v-model="selectedSpecialistId" 
        :label="`Selecteer een specialist voor uw afspraak | ${ specialism.name }`">
          <ButtonNext :disabled="!selectedSpecialistId" @click="showTimeSlots()"></ButtonNext>
      </AppointmentSelect>
    </AppointmentFormContainer>

    <!-- Select date and time for appointment -->
    <AppointmentFormContainer v-if="creationStep == 3">
      <ButtonBack @click="creationStep--"></ButtonBack>

      <div class="absolute top-29 flex justify-center items-center flex-col w-full max-w-6xl mx-auto gap-8">
        <div class="flex items-center gap-8 bg-red-50 rounded-lg p-3 shadow-sm w-auto">
          <Button 
            class="py-2! px-4! w-auto! whitespace-nowrap! bg-[#8B0000] text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed" 
            :disabled="!canGoPrevWeek" 
            @click="prevWeek()">
              Vorige week
          </Button>

          <p class="text-red-900 font-semibold text-center">{{ selectedMonth }} / {{ selectedYear }}</p>

          <Button 
            class="py-2! px-4! w-auto! whitespace-nowrap! bg-[#8B0000] text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed" 
            :disabled="!canGoNextWeek"  
            @click="nextWeek()">
              Volgende week
          </Button>
        </div>

        <div class="bg-white p-6 mx-6 rounded-lg shadow-inner max-h-[75vh] overflow-y-auto w-full max-w-6xl">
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
    </AppointmentFormContainer>

    <!-- Review selection and confirm appointment -->
    <AppointmentFormContainer v-if="creationStep == 4">
      <ButtonBack @click="creationStep--"></ButtonBack>

      <div class="w-full flex items-center justify-center h-full">
        <div class="w-full max-w-lg flex flex-col gap-6 bg-red-50 rounded-xl p-6 shadow-md">
          <AppointmentFormItem
            title="De afspraak is voor"
            :condition="validReferrals"
            :message="validReferrals.find(r => r.id === selectedReferralId)?.value"
            error="Er is nog geen behandeling gekozen">
          </AppointmentFormItem>

          <AppointmentFormItem
            title="Uw specialist"
            :condition="specialists"
            :message="specialists.find(s => s.id === selectedSpecialistId)?.value"
            error="Er is nog geen specialist gekozen">
          </AppointmentFormItem>

          <AppointmentFormItem
            title="Uw datum"
            :condition="newAppointment?.startTime"
            :message="newAppointment?.startTime.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric'})"
            error="Er is nog geen datum gekozen">
          </AppointmentFormItem>

          <AppointmentFormItem
            title="Uw tijd"
            :condition="newAppointment?.startTime"
            :message="`${newAppointment?.startTime.toLocaleTimeString('nl-NL', { hour:'2-digit', minute:'2-digit' })} -  ${newAppointment?.endTime.toLocaleTimeString('nl-NL', { hour:'2-digit', minute:'2-digit'})}`"
            error="Er is nog geen tijd gekozen">
          </AppointmentFormItem>

          <form @submit.prevent="submitAppointment" class="pt-4">
            <Button
              type="submit"
              class="w-full py-4 text-lg bg-green-600 hover:bg-green-500 text-white font-extrabold rounded-xl transition-colors">
                Bevestig afspraak
            </Button>
          </form>
        </div>
      </div>
    </AppointmentFormContainer>
  </main>
</template>
