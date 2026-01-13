import { onMounted, ref, computed } from 'vue';
import http from '@/services/http';
import { useRouter, useRoute } from 'vue-router';

export function useAppointmentEdit() {
  const router = useRouter();
  const route = useRoute();
  const appointmentId = Number(route.params.id);

  const existingAppointment = ref<any>(null);
  const specialistSchedule = ref<{ start: Date, end: Date }[]>([]);
  const appointmentDuration = ref<number | null>(null);
  const editStep = ref(1);

  const appointment = ref<{
    referral?: { id: number, value: string }
    specialist?: { id: number, value: string }
    date?: Date
    slot?: { start: Date, end: Date }
  }>({});

  const currentDate = new Date();
  const currentYear = currentDate.getFullYear();

  const now = new Date();
  const maxDate = new Date();

  // Get the week number of a given date (ISO week date system)
  function getDateWeek(date = new Date()): number {
    const d = new Date(date);
    d.setHours(0, 0, 0, 0);

    // Set to nearest Thursday (current date + 3 - current day of week)
    d.setDate(d.getDate() + 3 - ((d.getDay() + 6) % 7));

    // January 4th is always in week 1
    const week1 = new Date(d.getFullYear(), 0, 4);

    // Calculate week number
    return (
      1 + Math.round(((d.getTime() - week1.getTime()) / 86400000 - 3 + ((week1.getDay() + 6) % 7)) / 7)
    );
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

  const initialWeek = getDateWeek();
  const selectedWeek = ref<number>(initialWeek);
  const selectedYear = ref<number>(currentYear);

  const minWeek = initialWeek;
  const minYear = currentYear;

  const maxYear = currentYear + 0.5;
  const maxWeek = 52;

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

  const monthNames = ['januari', 'februari', 'maart', 'april', 'mei', 'juni', 'juli', 'augustus', 'september', 'oktober', 'november', 'december'];
  const selectedMonth = computed(() => {
    const mon = weekDates.value[0];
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

  async function loadAppointment() {
    try {
      const res = await http.get<any[]>('/appointment/own');
      const appointments = res.data;
      existingAppointment.value = appointments.find((a: any) => a.id === appointmentId);

      if (!existingAppointment.value) {
        alert('Afspraak niet gevonden');
        router.push('/patient/dashboard');
        return;
      }

      appointment.value.referral = {
        id: existingAppointment.value.referralId,
        value: existingAppointment.value.referral?.treatment?.description || ''
      };

      appointment.value.specialist = {
        id: existingAppointment.value.specialistId,
        value: `${existingAppointment.value.specialist?.firstName || ''} ${existingAppointment.value.specialist?.lastName || ''}`.trim()
      };

      const treatmentId = existingAppointment.value.referral?.treatment?.id;
      if (treatmentId) {
        await getDuration(treatmentId);
      }

      await getSchedule(existingAppointment.value.specialistId);

    } catch (e) {
      console.error(e);
      alert('Fout bij het ophalen van de afspraak');
      router.push('/patient/dashboard');
    }
  }

  async function getDuration(treatmentId: number) {
    try {
      const res = await http.get<any>(`/treatment/${treatmentId}`);
      appointmentDuration.value = res.data.duration;
    } catch (e) {
      console.error(e);
    }
  }

  async function getSchedule(specialistId: number) {
    try {
      const res = await http.get<any[]>(`/appointment/filter-by/specialist/${specialistId}`);

      specialistSchedule.value = res.data.map((appointment: any) => ({
        start: appointment.startTime,
        end: appointment.endTime,
        description: appointment.remark || 'Afspraak'
      }));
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

  function handleSlotSelect(slot: { date: Date; start: Date; end: Date }) {
    appointment.value.date = slot.date;
    appointment.value.slot = { start: slot.start, end: slot.end };
    editStep.value = 2;
  }

  async function submitUpdate() {
    if (!appointment.value.slot) {
      alert('Selecteer een nieuwe datum en tijd voor de afspraak');
      return;
    }

    const start = new Date(appointment.value.slot.start.getTime() + (60 * 60 * 1000));

    const dto = {
      StartTime: start,
      Remark: existingAppointment.value?.remark || ''
    };

    try {
      const res = await http.put<any>(`/appointment/${appointmentId}`, dto);

      if (res.status !== 200) {
        const err = res.data;
        alert('Fout bij het wijzigen van de afspraak: ' + (err.error || 'Onbekende fout'));
        return;
      }

      router.push('/patient/dashboard?updated=true');
    } catch (e: any) {
      console.error(e);
      const errMsg = e.response?.data?.error || 'Er is iets misgegaan bij het wijzigen van de afspraak';
      alert(errMsg);
    }
  }

  onMounted(async () => {
    maxDate.setMonth(maxDate.getMonth() + 6)

    await loadAppointment();
  });

  return {
    existingAppointment,
    appointment,
    editStep,
    selectedWeek,
    selectedYear,
    weekDates,
    selectedMonth,
    canGoPrevWeek,
    canGoNextWeek,
    now,
    maxDate,
    appointmentDuration,
    nextWeek,
    prevWeek,
    getScheduleForDate,
    handleSlotSelect,
    submitUpdate
  };
}
