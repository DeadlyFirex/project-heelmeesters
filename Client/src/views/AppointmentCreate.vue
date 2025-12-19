<script lang="ts" setup>
import Button from '@/components/Buttons/Button.vue';
import ButtonBack from '@/components/Buttons/ButtonBack.vue';
import ButtonNext from '@/components/Buttons/ButtonNext.vue';
import DaySlot from '@/components/DaySlot.vue';
import Header from '@/components/Header.vue';
import AppointmentSelect from '@/components/Inputs/AppointmentSelect.vue';
import AppointmentFormContainer from '@/components/AppointmentFormContainer.vue';
import AppointmentFormItem from '@/components/AppointmentFormItem.vue';
import router from '@/router';
import { onMounted, ref, computed, watch } from 'vue';
import axios from 'axios'

const creationStep = ref(1)
const token = JSON.parse(localStorage.getItem('user') ?? '').token
const headers = {Authorization: `Bearer ${token}`,}
const API_BASE_URL = 'http://localhost:8080'

const referrals = ref<{ id: number, value: string, specialism: number, treatment: number}[]>([]);
const selectedReferralId = ref<number | null>(null);
const specialists = ref<{ id: number, value: string }[]>([]);
const selectedSpecialistId = ref<number | null>(null);
const specialistSchedule = ref<{ start: Date, end: Date }[]>([]);
const appointmentDuration = ref<number | null>(null)

const appointment = ref<{
    referral?: { id: number, value: string }
    specialist?: { id: number, value: string }
    date?: Date
    slot?: { start: Date, end: Date }
}>({})

watch(selectedReferralId, async (val) => {
  const r = referrals.value.find(r => r.id === val)
  if (r) {
    appointment.value.referral = r
    // Fetch specialists for this referral's specialism
    await getSpecialist(r.specialism)
  }
})

watch(selectedSpecialistId, (val) => {
  const s = specialists.value.find(s => s.id === val)
  if (s) appointment.value.specialist = s
})

const userJson = localStorage.getItem('user');
const user = userJson ? JSON.parse(userJson) : {};

const currentDate = new Date();
const currentYear = currentDate.getFullYear();

// Date constraints
const now = new Date();
const maxDate = new Date();
maxDate.setFullYear(currentYear + 2);

// Computed properties
const validReferrals = computed(() => referrals.value);

const specialism = computed(() => {
  const selected = referrals.value.find(r => r.id === selectedReferralId.value)
  if (!selected) return null;
  const specialisms = JSON.parse(localStorage.getItem('specialisms') || '[]')
  return specialisms.find((s: any) => s.id === selected.specialism)
})

const duration = computed(() => appointmentDuration.value);

const newAppointment = computed(() => {
  if (!appointment.value.slot || !appointment.value.date) return null;
  return {
    startTime: appointment.value.slot.start,
    endTime: appointment.value.slot.end
  }
})

function getDateWeek() {
    const currentDate = new Date();
    const januaryFirst =
        new Date(currentDate.getFullYear(), 0, 1);
    const daysToNextMonday =
        (januaryFirst.getDay() === 1) ? 0 :
        (7 - januaryFirst.getDay()) % 7;
    const nextMonday =
        new Date(currentDate.getFullYear(), 0,
        januaryFirst.getDate() + daysToNextMonday);

    const currentTime = currentDate.getTime();
    const nextMondayTime = nextMonday.getTime();

    return (currentTime < nextMondayTime) ? 52 :
    (currentTime > nextMondayTime ?
    Math.ceil((currentTime - nextMondayTime) / (24 * 3600 * 1000 * 7)) : 1);
}

function getDatesOfWeek(week: number, year: number) {

  const simple = new Date(year, 0, 1 + (week - 1) * 7);

  const dow = simple.getDay();
  const isoMonday = new Date(simple);
  isoMonday.setDate(simple.getDate() - ((dow + 6) % 7));

  const days: Date[] = [];
  for (let i = 0; i < 7; i++) {
    const day = new Date(isoMonday);
    day.setDate(isoMonday.getDate() + i);
    days.push(day);
  }

  return days;
}

const initialWeek = getDateWeek();
const selectedWeek = ref<number>(initialWeek);
const selectedYear = ref<number>(currentYear);

const minWeek = initialWeek;
const minYear = currentYear;

const maxYear = currentYear + 2;
const maxWeek = 52;

const weekDates = computed(() => getDatesOfWeek(selectedWeek.value, selectedYear.value));

const canGoPrevWeek = computed(() => {
  if (selectedYear.value < minYear) return false;
  return !(selectedYear.value === minYear && selectedWeek.value <= minWeek);
});

const canGoNextWeek = computed(() => {
  if (selectedYear.value > maxYear) return false;
  return !(selectedYear.value === maxYear && selectedWeek.value >= maxWeek);
});


const monthNames = ['januari','februari','maart','april','mei','juni','juli','augustus','september','oktober','november','december'];
const selectedMonth = computed(() => {
    const mon = weekDates.value[0]; // maandag
    return mon ? monthNames[mon.getMonth()] : '';
});

function nextWeek() {
  if (!canGoNextWeek.value) return;

  if (selectedWeek.value === 52) {
    selectedWeek.value = 1;
    selectedYear.value++;
  } else {
    selectedWeek.value++;
  }
}

function prevWeek() {
  if (!canGoPrevWeek.value) return;

  if (selectedWeek.value === 1) {
    selectedWeek.value = 52;
    selectedYear.value--;
  } else {
    selectedWeek.value--;
  }
}

async function getReferrals(){
    try {
        const res = await axios.get(`${API_BASE_URL}/referral/active/own`, {headers});
        const Results = res.data.filter((r: any) => r.appointmentId === null)
        referrals.value = Results.map((r: any) => ({
            id: r.id,
            value: r.description,
            specialism: r.specialismId,
            treatment: r.treatmentId
        }));
    }
    catch (e) {
        console.error(e);
    }
}

async function getSpecialist(specialismId: number | null){
    try {
      const res = await axios.get(`${API_BASE_URL}/employee/filter-by/specialism/${specialismId}`, {headers});

      specialists.value = res.data.map((s: any) => ({
          id: s.id,
          value: `${s.firstName} ${s.lastName}`
      }));
    }
    catch (e) {
        console.error(e);
    }
}

async function getDuration(treatmentId: number | null) {
  try {
      const res = await axios.get(`${API_BASE_URL}/treatment/${treatmentId}`, {headers});
      appointmentDuration.value = res.data.duration;
  } catch (e) {
      console.error(e);
  }
}
async function getSchedule(specialistId: number | null) {
  try {
    const res = await axios.get(`${API_BASE_URL}/appointment/filter-by/specialist/${specialistId}`, {headers});

    specialistSchedule.value = res.data.map((appointment: any) => {
        return {
            start: appointment.startTime,
            end: appointment.endTime,
            description: appointment.remark || 'Afspraak'
        }
    })
  }
  catch (e) {
    console.error(e);
  }
}

function getScheduleForDate(date: Date) {
  return specialistSchedule.value.filter(event => {
    const start = new Date(event.start);

    return start.getFullYear() === date.getFullYear() &&
           start.getMonth() === date.getMonth() &&
           start.getDate() === date.getDate();
  });
}

async function showTimeSlots() {
  const selected = referrals.value.find(r => r.id === selectedReferralId.value)
  const treatmentId = selected ? selected.treatment : null

  if (selectedSpecialistId.value && treatmentId) {
    await getDuration(treatmentId)
    await getSchedule(selectedSpecialistId.value)
    creationStep.value++
  } else {
    console.warn('Geen specialist of treatment geselecteerd')
  }
}

function handleSlotSelect(slot: { date: Date; start: Date; end: Date }) {
  appointment.value.date = slot.date
  appointment.value.slot = { start: slot.start, end: slot.end }
  creationStep.value++;
}

async function submitAppointment() {
  if (!appointment.value.referral || !appointment.value.specialist || !appointment.value.date || !appointment.value.slot) {
    alert('Niet alle gegevens zijn ingevuld!')
    return
  }

  const start = new Date(appointment.value.slot.start.getTime() + (60 * 60 * 1000))

  const dto = {
    ReferralId: appointment.value.referral.id,
    SpecialistId: appointment.value.specialist.id,
    StartTime: start,
    Remark: ''
  }

  try {
    const res = await axios.post(`${API_BASE_URL}/appointment/create`, dto, {headers})

    if (res.status != 201) {
      const err = res.data
      alert('Fout bij het maken van de afspraak: ' + (err.error || 'Onbekende fout'))
      return
    }

    router.push('/appointments/confirm')
  } catch (e) {
    console.error(e)
    alert('Er is iets misgegaan bij het maken van de afspraak')
  }
}

onMounted(async () => {
  getReferrals()

  const specialismsResponse = await axios.get(`${API_BASE_URL}/specialism/all`, {headers});
  const specialisms = specialismsResponse.data;
  localStorage.setItem('specialisms', JSON.stringify(specialisms));

  const treatmentsResponse = await axios.get(`${API_BASE_URL}/treatment/all`, {headers});
  const treatments = treatmentsResponse.data;
  localStorage.setItem('treatments', JSON.stringify(treatments));
});
</script>

<template>
  <Header title="Patiënt"  :roles="user.roles"></Header>

  <main class="flex w-screen">
    <!-- Select referral and specialist for appointment -->
    <AppointmentFormContainer v-if="creationStep == 1">
      <div class="flex flex-col gap-4">
        <ButtonBack @click="$router.go(-1)"></ButtonBack>

        <AppointmentSelect
          id="Referral"
          :data="validReferrals"
          v-model="selectedReferralId"
          label="Selecteer een doorverwijzing voor uw afspraak">
        </AppointmentSelect>

        <AppointmentSelect
          id="Specialist"
          :data="specialists"
          v-model="selectedSpecialistId"
          :label="specialism
            ? `Selecteer een specialist | ${specialism.name}`
            : 'Selecteer een specialist'">
            <ButtonNext :disabled="!selectedReferralId || !selectedSpecialistId" @click="showTimeSlots()"></ButtonNext>
        </AppointmentSelect>
      </div>
    </AppointmentFormContainer>

    <!-- Select date and time for appointment -->
    <AppointmentFormContainer v-if="creationStep == 2">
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
    <AppointmentFormContainer v-if="creationStep == 3">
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
