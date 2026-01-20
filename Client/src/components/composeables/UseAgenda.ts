import { ref, onMounted, computed } from 'vue'

import timeGridPlugin from '@fullcalendar/timegrid'
import interactionPlugin from '@fullcalendar/interaction'
import { type EventInput, type EventClickArg } from '@fullcalendar/core'

import { type Event } from '@/types/event'
import { type Patient } from '@/types/patient'
import { type Employee } from '@/types/employee'
import { type Referral } from '@/types/referral'
import { type Treatment } from '@/types/treatment'
import { type Specialism } from '@/types/specialism'
import { type Appointment } from '@/types/appointment'

export function useAgenda(){

    const selectedEvent = ref<Event | null>(null)

    const calendarOptions = ref({
    plugins: [timeGridPlugin, interactionPlugin],
    initialView: 'timeGridWeek',
    locale: 'nl',
    firstDay: 1,
    events: [] as EventInput[],
    height: 400,
    contentHeight: 'auto',
    titleFormat: {year: 'numeric', month: 'long'} as any,
    buttonText: { today: 'Vandaag', month: 'maand', week: 'week', day: 'dag', list: 'lijst'},
    allDaySlot: false,
    slotMinTime: "08:00:00",
    slotMaxTime: "20:00:00",
    nowIndicator: true,
    eventInteractive: true,
    eventClick: function(info: EventClickArg){
        selectedEvent.value = {
        title: info.event.title,
        start: info.event.start ?? undefined,
        end: info.event.end ?? undefined,
        treatment: info.event.extendedProps.treatment,
        specialism: info.event.extendedProps.specialism,
        appointmentId: info.event.extendedProps.appointmentId as number
        } as Event
    }
    })

    const user = JSON.parse(localStorage.getItem("user") ?? "[]")

    const hasEvents = computed(() => {
      return (calendarOptions.value.events as EventInput[])
        .some(event => new Date(event.start as string) > new Date());
    });

    onMounted(async () => {
        const employeeMap = new Map<number, Employee>()
        const patientMap = new Map<number, Patient>()

        if(user.roles?.includes('PAT')){
            const employees = JSON.parse(localStorage.getItem("employees") ?? "[]")
            employees.forEach((e: Employee) => employeeMap.set(e.id, e))
        }
        else{
            const patients = JSON.parse(localStorage.getItem("patients") ?? "[]")
            patients.forEach((p: Patient) => patientMap.set(p.id, p))
        }

        const referrals = JSON.parse(localStorage.getItem("referrals") ?? "[]")
        const referralMap = new Map<number, Referral>()
        referrals.forEach((r: Referral) => referralMap.set(r.id, r))

        const treatments = JSON.parse(localStorage.getItem("treatments") ?? "[]")
        const treatmentMap = new Map<number, Treatment>()
        treatments.forEach((t: Treatment) => treatmentMap.set(t.id, t))

        const specialisms = JSON.parse(localStorage.getItem("specialisms") ?? "[]")
        const specialismMap = new Map<number, Specialism>()
        specialisms.forEach((s: Specialism) => specialismMap.set(s.id, s))

        const appointments = JSON.parse(localStorage.getItem("appointments") ?? "[]")

        const events: EventInput[] = appointments.map((appointment: Appointment) => {
            let title = null

            if(user.roles?.includes('PAT')){
                title = employeeMap.get(appointment.specialistId)
            }
            else{
                title = patientMap.get(appointment.patientId)
            }

            const referral = referralMap.get(appointment.referralId)
            const treatment = referral ? treatmentMap.get(referral?.treatmentId) : undefined
            const specialism = referral ? specialismMap.get(referral?.specialismId) : undefined

            return {
                title: title ? `${title.firstName} ${title.lastName}` : undefined,
                start: appointment.startTime,
                end: appointment.endTime,
                extendedProps: {
                    treatment: treatment?.description,
                    specialism: specialism?.name,
                    appointmentId: appointment.id
                }
            }
        })

        calendarOptions.value.events = events
    })

    return{
        calendarOptions,
        selectedEvent,
        hasEvents,
        user
    }
}
