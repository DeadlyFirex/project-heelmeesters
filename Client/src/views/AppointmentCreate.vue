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

const weekDates = computed(() => getDatesOfWeek(selectedWeek.value, selectedYear.value));

const monthNames = ['januari','februari','maart','april','mei','juni','juli','augustus','september','oktober','november','december'];
const selectedMonth = computed(() => {
    const mon = weekDates.value[0]; // maandag
    return mon ? monthNames[mon.getMonth()] : '';
});

function nextWeek() {
  if (selectedWeek.value === 52) {
    selectedWeek.value = 1;
    selectedYear.value++;
  } else {
    selectedWeek.value++;
  }
}

function prevWeek() {
  if (selectedWeek.value === 1) {
    selectedWeek.value = 52;
    selectedYear.value--;
  } else {
    selectedWeek.value--;
  }
}

async function getReferrals(){
    try {
        const res = await axios.get(`http://localhost:8080/referral/active/own`, {headers});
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
      const res = await axios.get(`http://localhost:8080/employee/filter-by/specialism/${specialismId}`, {headers});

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
      const res = await axios.get(`http://localhost:8080/treatment/${treatmentId}`, {headers});

      appointmentDuration.value = res.data.duration;
    }
    catch (e) {
        console.error(e);
    }
}

async function getSchedule(specialistId: number | null) {
  try {
    const res = await axios.get(`http://localhost:8080/appointment/filter-by/specialist/${specialistId}`, {headers});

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

  const dto = {
    ReferralId: appointment.value.referral.id,
    SpecialistId: appointment.value.specialist.id,
    StartTime: appointment.value.slot.start,
    Remark: ''
  }

  try {
    const res = await axios.post('http://localhost:8080/appointment/create', dto, {headers})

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
          <div>
        <Button
          type="button"
          variant="primary"
          class="px-6 py-3"
          @click="$router.push('/patient/agenda')"
        >
          <- Agenda
        </Button>
      </div>
          <div class="w-full max-w-md flex flex-col gap-4">
            <label for="Referral" class="text-gray-700 font-medium">Selecteer een doorverwijzing voor uw afspraak</label>
            <Select id="Referral" :data="referrals" v-model="selectedReferralId" noLabel></Select>
            <Button
              @click="creationStep++; getSpecialist(specialismId)"
              class="w-full max-w-xs mx-auto py-3 bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors"
            >
              Volgende
            </Button>
          </div>
        </div>

        <div v-if="creationStep == 2" class="flex flex-col items-center justify-center w-full p-6 gap-4 relative">
          <Button
            @click="creationStep--"
            class="absolute top-4 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm"
          >
            Terug
          </Button>

          <div class="w-full max-w-md flex flex-col gap-4 items-center">
            <label for="Specialist" class="text-gray-700 font-medium">Selecteer een specialist voor uw afspraak</label>
            <Select id="Specialist" :data="specialists" v-model="selectedSpecialistId" noLabel></Select>

            <Button
              @click="showTimeSlots()"
              class="w-full max-w-xs py-3 bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors"
            >
              Volgende
            </Button>
          </div>
        </div>

        <div v-if="creationStep == 3" class="flex flex-col items-center w-full p-6 gap-6">
          <Button
            @click="creationStep--"
            class="absolute top-29 left-4 py-2 px-3 max-w-[10vw] bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors text-sm"
          >
            Terug
          </Button>


          <div class="flex items-center gap-4 mb-4 bg-red-50 rounded-lg p-3 shadow-sm">
            <Button class="py-1 px-3 bg-[#8B0000] hover:bg-red-700 text-white rounded-lg text-sm" @click="prevWeek()">Vorige week</Button>
            <p class="text-red-900 font-semibold text-center">{{ selectedMonth }} / {{ selectedYear }}</p>
            <Button class="py-1 px-3 bg-[#8B0000] hover:bg-red-700 text-white rounded-lg text-sm" @click="nextWeek()">Volgende week</Button>
          </div>

          <div
            class="bg-gray-800/20 p-6 rounded-lg shadow-inner max-h-[80vh] overflow-y-auto w-full max-w-6xl mx-auto"
          >
            <div class="grid grid-cols-7 gap-3">
              <DaySlot
                v-for="day in weekDates"
                :key="day.toISOString()"
                :date="day"
                :schedule="getScheduleForDate(day)"
                :duration="appointmentDuration"
                @select="(slot) => { handleSlotSelect(slot)}"
              />
            </div>
          </div>
          </div>

        <div v-if="creationStep == 4" class="flex flex-col items-center gap-4 p-6">
          <Button @click="creationStep--" class="w-full max-w-xs py-3 bg-[#8B0000] hover:bg-red-700 text-white font-bold rounded-lg transition-colors">
            Terug
          </Button>

          <div class="w-full max-w-md flex flex-col gap-2 bg-red-50 rounded-lg p-4 shadow-sm">
          <div>
            <p class="font-semibold text-gray-700">De afspraak is voor:</p>
            <p>{{ appointment.referral?.value ?? 'Nog niet gekozen' }}</p>
          </div>
          <div>
            <p class="font-semibold text-gray-700">Uw specialist:</p>
            <p>{{ appointment.specialist?.value ?? 'Nog niet gekozen' }}</p>
          </div>
          <div>
            <p class="font-semibold text-gray-700">Uw datum:</p>
            <p>{{ appointment.date ? appointment.date.toLocaleDateString('nl-NL', { weekday:'long', day:'numeric', month:'long', year:'numeric' }) : 'Nog niet gekozen' }}</p>
          </div>
          <div>
            <p class="font-semibold text-gray-700">Uw tijd:</p>
            <p v-if="appointment.slot">
              {{ appointment.slot.start.toLocaleTimeString('nl-NL', { hour:'2-digit', minute:'2-digit' }) }} -
              {{ appointment.slot.end.toLocaleTimeString('nl-NL', { hour:'2-digit', minute:'2-digit' }) }}
            </p>
            <p v-else>Nog niet gekozen</p>
          </div>
          <form @submit.prevent="submitAppointment">
      <Button type="submit" class="mt-4 w-full max-w-xs py-3 bg-green-600 hover:bg-green-500 text-white font-bold rounded-lg transition-colors">
        Bevestig Afspraak
      </Button>
    </form>
        </div>
</div>
    </main>
</template>
