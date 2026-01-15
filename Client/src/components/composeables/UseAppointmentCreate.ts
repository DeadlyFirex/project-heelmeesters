import { ref, computed, watch, onMounted } from 'vue';
import http from '@/services/http';
import router from '@/router';

export function useAppointmentCreate() {
  const creationStep = ref(1);

  const referrals = ref<{ id: number, value: string, specialism: number, treatment: number }[]>([]);
  const selectedReferralId = ref<number | null>(null);
  const specialists = ref<{ id: number, value: string }[]>([]);
  const selectedSpecialistId = ref<number | null>(null);
  const specialistSchedule = ref<{ start: Date, end: Date }[]>([]);
  const appointmentDuration = ref<number | null>(null);

  const appointment = ref<{
    referral?: { id: number, value: string }
    specialist?: { id: number, value: string }
    date?: Date
    slot?: { start: Date, end: Date }
  }>({});

  const userJson = localStorage.getItem('user');
  const user = userJson ? JSON.parse(userJson) : {};

  const currentDate = new Date();
  const currentYear = currentDate.getFullYear();

  const now = ref(new Date());
  const maxDate = new Date();

  const initialWeek = getDateWeek();
  const selectedWeek = ref<number>(initialWeek);
  const selectedYear = ref<number>(currentYear);

  const minWeek = initialWeek;
  const minYear = currentYear;

  const maxYear = currentYear + 2;
  const maxWeek = 52;

  const monthNames = ['januari', 'februari', 'maart', 'april', 'mei', 'juni', 'juli', 'augustus', 'september', 'oktober', 'november', 'december'];

  // Computed properties
  const validReferrals = computed(() => referrals.value);

  const specialism = computed(() => {
    const selected = referrals.value.find(r => r.id === selectedReferralId.value);
    if (!selected) return null;
    const specialisms = JSON.parse(localStorage.getItem('specialisms') || '[]');
    return specialisms.find((s: any) => s.id === selected.specialism);
  });

  const duration = computed(() => appointmentDuration.value);

  const newAppointment = computed(() => {
    if (!appointment.value.slot || !appointment.value.date) return null;
    return {
      startTime: appointment.value.slot.start,
      endTime: appointment.value.slot.end
    };
  });

  const weekDates = computed(() => getDatesOfWeek(selectedWeek.value, selectedYear.value));

  const canGoPrevWeek = computed(() => {
    if (selectedYear.value < minYear) return false;
    return !(selectedYear.value === minYear && selectedWeek.value <= minWeek);
  });

  const canGoNextWeek = computed(() => {
    const [weekStart] = weekDates.value

    if (!weekStart) return false

    const nextWeekStart = new Date(weekStart)
    nextWeekStart.setDate(weekStart.getDate() + 7)

    return nextWeekStart <= maxDate
  })

  const selectedMonth = computed(() => {
    const mon = weekDates.value[0];
    return mon ? monthNames[mon.getMonth()] : '';
  });

  // Watchers
  watch(selectedReferralId, async (val) => {
    const r = referrals.value.find(r => r.id === val);
    if (r) {
      appointment.value.referral = r;
      await getSpecialist(r.specialism);
    }
  });

  watch(selectedSpecialistId, (val) => {
    const s = specialists.value.find(s => s.id === val);
    if (s) appointment.value.specialist = s;
  });

  // Functions
  // function getDateWeek() {
  //   //   const currentDate = new Date()
  //   //   const januaryFirst = new Date(currentDate.getFullYear(), 0, 1);
  //   //   const daysToNextMonday = Math.floor((currentDate.getTime() - januaryFirst.getTime()) / (24 * 60 * 60 * 1000));
  //   //   const nextMonday = new Date(currentDate.getFullYear(), 0, januaryFirst.getDate() + daysToNextMonday);
  //   //
  //   //   const currentTime = currentDate.getTime();
  //   //   const nextMondayTime = nextMonday.getTime();
  //   //
  //   //   return (currentTime < nextMondayTime) ? 52 :
  //   //     (currentTime > nextMondayTime ? Math.ceil((currentTime - nextMondayTime) / (24 * 3600 * 1000 * 7)) : 1);
  //   // }

  function getDateWeek() {
    const currentDate = new Date();
    const startDate = new Date(currentDate.getFullYear(), 0, 1);
    const days = Math.floor((currentDate.getTime() - startDate.getTime()) / (24 * 60 * 60 * 1000));
    return Math.ceil((days + startDate.getDay()) / 7);
  }

  function getDatesOfWeek(week: number, year: number) {
    const simple = new Date(year, 0, 1 + (week - 1) * 7);
    const dow = simple.getDay();
    const isoMonday = new Date(simple);
    isoMonday.setDate(simple.getDate() - ((dow + 6) % 7));

    const days: Date[] = [];
    for (let i = 0; i < 5; i++) {
      const day = new Date(isoMonday);
      day.setDate(isoMonday.getDate() + i);
      days.push(day);
    }

    return days;
  }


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

  async function getReferrals() {
    try {
      const res = await http.get(`/referral/active/own`);
      const Results = (res.data as any[]).filter((r: any) => r.appointmentId === null);
      referrals.value = Results.map((r: any) => ({
        id: r.id,
        value: r.description,
        specialism: r.specialismId,
        treatment: r.treatmentId
      }));
    } catch (e) {
      console.error(e);
    }
  }

  async function getSpecialist(specialismId: number | null) {
    try {
      const res = await http.get(`/employee/filter-by/specialism/${specialismId}`);
      specialists.value = (res.data as any[]).map((s: any) => ({
        id: s.id,
        value: `${s.firstName} ${s.lastName}`
      }));
    } catch (e) {
      console.error(e);
    }
  }

  async function getDuration(treatmentId: number | null) {
    try {
      const res = await http.get(`/treatment/${treatmentId}`);
      appointmentDuration.value = (res.data as any).duration;
    } catch (e) {
      console.error(e);
    }
  }

  async function getSchedule(specialistId: number | null) {
    try {
      const res = await http.get(`/appointment/filter-by/specialist/${specialistId}`);
      specialistSchedule.value = (res.data as any[]).map((appointment: any) => {
        return {
          start: appointment.startTime,
          end: appointment.endTime,
          description: appointment.remark || 'Afspraak'
        };
      });
    } catch (e) {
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
    const selected = referrals.value.find(r => r.id === selectedReferralId.value);
    const treatmentId = selected ? selected.treatment : null;

    if (selectedSpecialistId.value && treatmentId) {
      await getDuration(treatmentId);
      await getSchedule(selectedSpecialistId.value);
      creationStep.value++;
    } else {
      console.warn('Geen specialist of treatment geselecteerd');
    }
  }

  function handleSlotSelect(slot: { date: Date; start: Date; end: Date }) {
    appointment.value.date = slot.date;
    appointment.value.slot = { start: slot.start, end: slot.end };
    creationStep.value++;
  }

  async function submitAppointment() {
    if (!appointment.value.referral || !appointment.value.specialist || !appointment.value.date || !appointment.value.slot) {
      alert('Niet alle gegevens zijn ingevuld!');
      return;
    }

    const start = new Date(appointment.value.slot.start.getTime() + (60 * 60 * 1000));

    const dto = {
      ReferralId: appointment.value.referral.id,
      SpecialistId: appointment.value.specialist.id,
      StartTime: start,
      Remark: ''
    };

    try {
      const res = await http.post('/appointment/create', dto);

      if (res.status != 201) {
        const err = res.data as any;
        alert('Fout bij het maken van de afspraak: ' + (err.error || 'Onbekende fout'));
        return;
      }

      router.push('/appointments/confirm');
    } catch (e) {
      console.error(e);
      alert('Er is iets misgegaan bij het maken van de afspraak');
    }
  }

  onMounted(async () => {
    maxDate.setMonth(maxDate.getMonth() + 6)
    getReferrals();

    const specialismsResponse = await http.get('/specialism/all');
    const specialisms = specialismsResponse.data;
    localStorage.setItem('specialisms', JSON.stringify(specialisms));

    const treatmentsResponse = await http.get('/treatment/all');
    const treatments = treatmentsResponse.data;
    localStorage.setItem('treatments', JSON.stringify(treatments));
  });

  return {
    creationStep,
    referrals,
    selectedReferralId,
    specialists,
    selectedSpecialistId,
    user,
    now,
    maxDate,
    selectedWeek,
    selectedYear,
    validReferrals,
    specialism,
    duration,
    newAppointment,
    weekDates,
    canGoPrevWeek,
    canGoNextWeek,
    selectedMonth,
    nextWeek,
    prevWeek,
    getScheduleForDate,
    showTimeSlots,
    handleSlotSelect,
    submitAppointment
  };
}
