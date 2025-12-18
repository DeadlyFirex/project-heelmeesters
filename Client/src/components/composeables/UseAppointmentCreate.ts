import { onMounted, ref, computed, watch } from 'vue';
import router from '@/router';

import http from '@/services/http';

import { type Employee } from '@/types/employee'
import { type Referral } from '@/types/referral'
import { type Treatment } from '@/types/treatment'
import { type Specialism } from '@/types/specialism'
import { type Appointment } from '@/types/appointment'

export function useAppointmentCreate(){
    const appointments: Appointment[] = JSON.parse(localStorage.getItem("appointments") ?? "[]")
    const newAppointment = ref<Appointment>({
                            id: 0,
                            patientId: 0,
                            specialistId: 0,
                            referralId: 0,
                            startTime: new Date(),
                            endTime: new Date(),
                            remark: '',
                            result: null
                        });

    const creationStep = ref(1)
    const validReferrals = ref<{ id: number, value: string, specialism: number, treatment: number}[]>([]);
    const selectedReferralId = ref<number | null>(null);
    const specialists = ref<{ id: number, value: string }[]>([]);
    const selectedSpecialistId = ref<number | null>(null);
    const schedule = ref<{ start: Date, end: Date }[]>([]);
           
    const user = JSON.parse(localStorage.getItem("user") ?? "[]")
    const employees = JSON.parse(localStorage.getItem("employees") ?? "[]")
    const referrals = JSON.parse(localStorage.getItem("referrals") ?? "[]")
    const treatments = JSON.parse(localStorage.getItem("treatments") ?? "[]")
    const specialisms = JSON.parse(localStorage.getItem("specialisms") ?? "[]")
    
    const employeeMap = new Map<number, Employee>()
    const referralMap = new Map<number, Referral>()
    const treatmentMap = new Map<number, Treatment>()
    const specialismMap = new Map<number, Specialism>()

    const now = new Date()
    const initialWeek = getDateWeek();
    const currentYear = now.getFullYear();
    const selectedWeek = ref<number>(initialWeek);
    const selectedYear = ref<number>(currentYear);
    const maxDate = new Date(now)
    const minWeek = initialWeek;
    const minYear = currentYear;
    const monthNames = ['januari','februari','maart','april','mei','juni','juli','augustus','september','oktober','november','december'];

    const weekDates = computed(() => getDatesOfWeek(selectedWeek.value, selectedYear.value));

    const canGoPrevWeek = computed(() => {
        if (selectedYear.value < minYear) return false;
        if (selectedYear.value === minYear && selectedWeek.value <= minWeek) return false;
        return true;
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

    const specialismId = computed(() => {
        const selectedReferral = validReferrals.value.find(r => r.id === selectedReferralId.value)
        return selectedReferral ? selectedReferral.specialism : null
    })

    const specialism = computed(() => {
        const specialism: Specialism = specialisms.find((s: Specialism) => s.id === specialismId.value) ?? null
        return specialism
    })

    const treatmentId = computed(() => {
        const selectedReferral = validReferrals.value.find(r => r.id === selectedReferralId.value)
        return selectedReferral ? selectedReferral.treatment : null
    })

    const duration = computed(() => {
        const treatment: Treatment = treatments.find((t: Treatment) => t.id === treatmentId.value) ?? null
        return treatment.duration
    })

    watch(selectedReferralId, (val) => {
        if (!newAppointment.value) return

        const r = validReferrals.value.find(r => r.id === val)
        if (r) newAppointment.value.referralId = r.id
    })

    watch(selectedSpecialistId, (val) => {
        if (!newAppointment.value) return

        const s = specialists.value.find(s => s.id === val)
        if (s) newAppointment.value.specialistId = s.id
    })

    watch(selectedReferralId, (val) => {
        if (!val || !specialismId.value) return
        setSpecialist(specialismId.value)
    })

    // Get the week number of a given date
    function getDateWeek(date = new Date()): number {
        const d = new Date(date)
        d.setHours(0, 0, 0, 0)

        d.setDate(d.getDate() + 3 - ((d.getDay() + 6) % 7))

        const week1 = new Date(d.getFullYear(), 0, 4)

        return (
            1 + Math.round(((d.getTime() - week1.getTime()) / 86400000 - 3 + ((week1.getDay() + 6) % 7)) / 7
            )
        )
    }

    // Get all dates of a given week in a given year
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

    function setReferrals(){
        try {
        validReferrals.value = referrals
                                .filter((referral: Referral) => referral.appointmentId === null)
                                .map((referral: Referral) => {
                                const treatment = referral ? treatmentMap.get(referral?.treatmentId) : undefined
                                const specialism = referral ? specialismMap.get(referral?.specialismId) : undefined
                                    return{
                                    id: referral.id,
                                    value: `${treatment?.description} | ${specialism?.name}`,
                                    treatment: treatment?.id,
                                    specialism: specialism?.id
                                }
                                });
        }
        catch (e) {
            console.error(e);
        }
    }

    function setSpecialist(specialismId: number | null){
        if (specialismId === null) {
            specialists.value = []
            return
        }

        const specialism: Specialism = specialisms.find((s: Specialism) => s.id === specialismId) ?? null

        try {
            specialists.value = employees
            .filter((employee: Employee) => employee.specializations.includes(specialism.code))
            .map((employee: Employee) => ({
                id: employee.id,
                value: `${employee.firstName} ${employee.lastName}`
            }))
        } catch (e) {
            console.error(e)
        }
    }

    async function setSchedule(specialistId: number | null) {
        try {
            const res = await http.get<Appointment[]>(`/appointment/filter-by/specialist/${specialistId}`);
            const specialistSchedule = res.data.map((appointment: any) => {
                return {
                    start: appointment.startTime,
                    end: appointment.endTime,
                }
            })

            const patientSchedule = appointments.map((appointment: any) => {
                return {
                    start: appointment.startTime,
                    end: appointment.endTime,
                }
            })

            schedule.value = [...specialistSchedule, ...patientSchedule]
        }
        catch (e) {
            console.error(e);
        }
    }

    function getScheduleForDate(date: Date) {
        return schedule.value.filter(event => {
            const start = new Date(event.start);

            return start.getFullYear() === date.getFullYear() &&
            start.getMonth() === date.getMonth() &&
            start.getDate() === date.getDate();
        });
    }

    async function showTimeSlots() {
        if (selectedSpecialistId.value && treatmentId.value) {
            await setSchedule(selectedSpecialistId.value)
            creationStep.value++
        } else {
            console.warn('Geen specialist of treatment geselecteerd')
        }
    }

    function handleSlotSelect(slot: { date: Date; start: Date; end: Date }) {
        if (!newAppointment.value) return
        
        newAppointment.value.startTime = slot.start
        newAppointment.value.endTime = slot.end
        
        creationStep.value++;
    }

    async function submitAppointment() {
        if (!newAppointment.value) return

        const dto = {
            StartTime: new Date(newAppointment.value.startTime.getTime() + (60 * 60 * 1000)),
            SpecialistId: newAppointment.value.specialistId,
            ReferralId: newAppointment.value.referralId,
            Remark: ''
        }

        try {
            await http.post('/appointment/create', dto)

            const appointments = await http.get<Appointment[]>(`/appointment/filter-by/patient/${user.id}`);
            localStorage.setItem('appointments', JSON.stringify(appointments));

            router.push('/appointments/confirm')
        } catch (e) {
            console.error(e)
        }
    }

    onMounted(async () => {
        employees.forEach((e: Employee) => employeeMap.set(e.id, e))
        referrals.forEach((r: Referral) => referralMap.set(r.id, r))
        treatments.forEach((t: Treatment) => treatmentMap.set(t.id, t))
        specialisms.forEach((s: Specialism) => specialismMap.set(s.id, s))
        maxDate.setMonth(maxDate.getMonth() + 6)

        setReferrals()
    });

    return{
        user,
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
    }
}
