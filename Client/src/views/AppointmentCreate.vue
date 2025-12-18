<script lang="ts" setup>
import Button from '@/components/Buttons/Button.vue';
import DaySlot from '@/components/DaySlot.vue';
import Header from '@/components/Header.vue';
import Select from '@/components/Inputs/Select.vue';
import ButtonNavigation from '@/components/Buttons/ButtonNavigation.vue';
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
const upcommingSchedule = ref<{ start: Date, end: Date }[]>([]);
const appointmentDuration = ref<number | null>(null)

const appointment = ref<{
    referral?: { id: number, value: string }
    specialist?: { id: number, value: string }
    date?: Date
    slot?: { start: Date, end: Date }
}>({})

watch(selectedReferralId, (val) => {
  const r = referrals.value.find(r => r.id === val)
  if (r) appointment.value.referral = r
})

watch(selectedSpecialistId, (val) => {
  const s = specialists.value.find(s => s.id === val)
  if (s) appointment.value.specialist = s
})

const userJson = localStorage.getItem('user');
const userId = userJson ? JSON.parse(userJson).id : null;

const currentDate = new Date();
const currentYear = currentDate.getFullYear();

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
  if (selectedYear.value === minYear && selectedWeek.value <= minWeek) return false;
  return true;
});

const canGoNextWeek = computed(() => {
  if (selectedYear.value > maxYear) return false;
  if (selectedYear.value === maxYear && selectedWeek.value >= maxWeek) return false;
  return true;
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

const specialismId = computed(() => {
  const selected = referrals.value.find(r => r.id === selectedReferralId.value)
  return selected ? selected.specialism : null
})

const treatmentId = computed(() => {
  const selected = referrals.value.find(r => r.id === selectedReferralId.value)
  return selected ? selected.treatment : null
})

async function getDuration(treatmentId: number | null) {
  try {
      const res = await axios.get(`${API_BASE_URL}/treatment/${treatmentId}`, {headers});

      appointmentDuration.value = res.data.duration;
    }
    catch (e) {
        console.error(e);
    }
}

async function getSchedule(specialistId: number | null) {
  try {
    const res = await axios.get(`${API_BASE_URL}/appointment/filter-by/specialist/${specialistId}`, {headers});

    specialistSchedule.value = res.data.map((appointment: any) => {
        return {
            start: appointment.start,
            end: appointment.end,
            description: appointment.treatmentDescription
        }
    })
  }
  catch (e) {
    console.error(e);
  }
}

function getScheduleForDate(date: Date) {
  return upcommingSchedule.value.filter(event => {
    const start = new Date(event.start);

    return start.getFullYear() === date.getFullYear() &&
           start.getMonth() === date.getMonth() &&
           start.getDate() === date.getDate();
  });
}

async function showTimeSlots() {
  if (selectedSpecialistId.value && treatmentId.value) {
    await getDuration(treatmentId.value)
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
  
    const treatmentsResponse = await axios.get(`${API_BASE_URL}/treatment/all`, {headers});
  const treatments = treatmentsResponse.data;
  localStorage.setItem('treatments', JSON.stringify(treatments));
});
</script>

<template>
  <Header title="Patiënt">
    <ButtonNavigation
      type="button"
      @click="$router.push('/patient/dashboard')">
        Dashboard
    </ButtonNavigation>

    <ButtonNavigation
      type="button"
      @click="$router.push('/patient/agenda')">
        Mijn agenda
    </ButtonNavigation>

    <ButtonNavigation
      type="button"
      @click="$router.push('/appointments/create')">
        Afspraak maken
    </ButtonNavigation>
  </Header>

  <main class="flex w-screen">
    <div v-if="creationStep == 1" class="flex flex-col items-center justify-center w-full p-6 gap-4">
      <Button
        class="absolute top-29 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm"
        @click="$router.go(-1)">
          Terug
      </Button>

      <div class="w-full max-w-md flex flex-col gap-4">
        <label for="Referral" class="text-gray-700 font-medium">Selecteer een doorverwijzing voor uw afspraak</label>
        <Select id="Referral" :data="referrals" v-model="selectedReferralId" noLabel></Select>

        <Button
          @click="creationStep++; getSpecialist(specialismId)"
          class="w-full max-w-xs mx-auto py-3 bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors">
            Volgende
        </Button>
      </div>
    </div>

    <div v-if="creationStep == 2" class="flex flex-col items-center justify-center w-full p-6 gap-4 relative">
      <Button
        @click="creationStep--"
        class="absolute top-4 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm">
          Terug
      </Button>

      <div class="w-full max-w-md flex flex-col gap-4">
        <label for="Specialist" class="text-gray-700 font-medium">Selecteer een specialist voor uw afspraak</label>
        <Select id="Specialist" :data="specialists" v-model="selectedSpecialistId" noLabel></Select>

        <Button
          @click="showTimeSlots()"
          class="w-full max-w-xs mx-auto py-3 bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors">
            Volgende
        </Button>
      </div>
    </div>

    <div v-if="creationStep == 3" class="flex flex-col items-center w-full p-6 gap-6">
      <Button
        @click="creationStep--"
        class="absolute top-29 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm">
          Terug
      </Button>

      <div class="flex items-center gap-4 mb-4 bg-red-50 rounded-lg p-3 shadow-sm">
        <Button class="py-1 px-3 bg-[#8B0000] text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed" :disabled="!canGoPrevWeek" @click="prevWeek()">Vorige week</Button>

        <p class="text-red-900 font-semibold text-center">{{ selectedMonth }} / {{ selectedYear }}</p>

        <Button class="py-1 px-3 bg-[#8B0000] text-white rounded-lg text-sm disabled:opacity-40 disabled:cursor-not-allowed" :disabled="!canGoNextWeek"  @click="nextWeek()">Volgende week</Button>
      </div>

      <div class="bg-white p-6 rounded-lg shadow-inner max-h-[80vh] overflow-y-auto w-full max-w-6xl mx-auto">
        <div class="grid grid-cols-7 gap-3">
          <DaySlot
            v-for="day in weekDates"
            :key="day.toISOString()"
            :date="day"
            :schedule="getScheduleForDate(day)"
            :duration="appointmentDuration"
            @select="(slot) => { handleSlotSelect(slot)}"
          ></DaySlot>
        </div>
      </div>
    </div>

    <div v-if="creationStep == 4" class="w-full flex flex-col items-center gap-4 p-6">
      <Button
        @click="creationStep--"
        class="absolute top-29 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm">
          Terug
      </Button>

      <div class="w-full flex items-center justify-center h-full pt-34">
        <div class="w-full max-w-lg flex flex-col gap-6 bg-red-50 rounded-xl p-6 shadow-md">

          <div>
            <p class="font-black text-xl">De afspraak is voor</p>
            <p class="text-m">{{ appointment.referral?.value ?? 'Nog niet gekozen' }}</p>
          </div>

          <div>
            <p class="font-black text-xl">Uw specialist</p>
            <p class="text-m">{{ appointment.specialist?.value ?? 'Nog niet gekozen' }}</p>
          </div>

          <div>
            <p class="font-black text-xl">Uw datum</p>
            <p class="text-m">
              {{ appointment.date ? appointment.date.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric'}) : 'Nog niet gekozen'}}
            </p>
          </div>

          <div>
            <p class="font-black text-xl">Uw tijd</p>

            <p v-if="appointment.slot" class="text-m">
              {{ appointment.slot.start.toLocaleTimeString('nl-NL', { hour:'2-digit', minute:'2-digit' }) }}
              -
              {{ appointment.slot.end.toLocaleTimeString('nl-NL', { hour:'2-digit', minute:'2-digit' }) }}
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
