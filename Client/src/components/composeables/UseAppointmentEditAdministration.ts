import { ref, computed, onMounted } from 'vue'
import http from '@/services/http'
import router from '@/router'

interface AppointmentSlot {
  startTime: string
  endTime: string
}

interface UserResponse {
  id: number
  firstName: string
  lastName: string
}

export function UseAppointmentEditAdministration() {
  const route = router.currentRoute
  const appointmentId = Number(route.value.params.id)

  const existingAppointment = ref<any>(null)
  const appointment = ref<{ date?: Date; slot?: { start: Date; end: Date } }>({})
  const appointmentDuration = ref<number>(30)
  const specialistSchedule = ref<{ start: Date; end: Date }[]>([])
  const editStep = ref(1)

  const now = new Date()
  const maxDate = new Date()
  maxDate.setMonth(maxDate.getMonth() + 6)

  const currentYear = now.getFullYear()
  const initialWeek = getWeekNumber(now)
  const selectedWeek = ref(initialWeek)
  const selectedYear = ref(currentYear)

  const weekDates = computed(() => getDatesOfWeek(selectedWeek.value, selectedYear.value))
  const selectedMonth = computed(() => weekDates.value[0]?.toLocaleString('nl-NL', { month: 'long' }) || '')

  const canGoPrevWeek = computed(() => !(selectedYear.value === currentYear && selectedWeek.value <= initialWeek))
  const canGoNextWeek = computed(() => {
    const firstDay = weekDates.value[0]
    if (!firstDay) return false
    const nextWeekStart = new Date(firstDay)
    nextWeekStart.setDate(nextWeekStart.getDate() + 7)
    return nextWeekStart <= maxDate
  })

  function nextWeek() {
    if (!canGoNextWeek.value) return
    if (selectedWeek.value === 52) { selectedWeek.value = 1; selectedYear.value++ }
    else selectedWeek.value++
  }

  function prevWeek() {
    if (!canGoPrevWeek.value) return
    if (selectedWeek.value === 1) { selectedWeek.value = 52; selectedYear.value-- }
    else selectedWeek.value--
  }

  // --- Refs voor patient en specialist namen ---
  const patientName = ref('Unknown')
  const specialistName = ref('Unknown')

  // --- Helper om user op te halen ---
  const fetchUserName = async (userId: number) => {
    try {
      const res = await http.get<UserResponse>(`/user/${userId}`)
      return `${res.data.firstName} ${res.data.lastName}`
    } catch (e) {
      console.error(`Failed to fetch user ${userId}`, e)
      return 'Unknown'
    }
  }

  async function loadAppointment() {
    try {
      const res = await http.get<any>(`/administration/appointments/${appointmentId}`)
      existingAppointment.value = res.data

      const scheduleRes = await http.get<AppointmentSlot[]>(`/appointment/filter-by/specialist/${existingAppointment.value.specialistId}`)
      specialistSchedule.value = scheduleRes.data.map(a => ({
        start: new Date(a.startTime),
        end: new Date(a.endTime)
      }))

      appointmentDuration.value = existingAppointment.value.referral?.treatment?.duration ?? 30

      // --- Laad namen direct in refs ---
      if (existingAppointment.value.patientId)
        patientName.value = await fetchUserName(existingAppointment.value.patientId)
      if (existingAppointment.value.specialistId)
        specialistName.value = await fetchUserName(existingAppointment.value.specialistId)

    } catch (e) {
      console.error(e)
      alert('Failed to load appointment')
      router.push('/administration/appointments')
    }
  }

  function getScheduleForDate(date: Date) {
    return specialistSchedule.value.filter(ev => {
      return ev.start.getFullYear() === date.getFullYear()
          && ev.start.getMonth() === date.getMonth()
          && ev.start.getDate() === date.getDate()
    })
  }

  function handleSlotSelect(slot: { date: Date; start: Date; end: Date }) {
    appointment.value.date = slot.date
    appointment.value.slot = { start: slot.start, end: slot.end }
    editStep.value = 2
  }

  async function submitUpdate() {
    if (!appointment.value.slot) { alert('Select a new date/time'); return }

    try {
      const startUtc = new Date(appointment.value.slot.start.getTime() - appointment.value.slot.start.getTimezoneOffset() * 60000)
      const dto = {
        StartTime: startUtc.toISOString(), // UTC
        Remark: existingAppointment.value.remark || ''
      }
      await http.put(`/administration/update/${appointmentId}`, dto)
      alert('Appointment updated successfully')
      router.push('/administration/appointments')
    } catch (e: any) {
      console.error(e)
      alert(e.response?.data?.error || 'Failed to update appointment')
    }
  }

  function getWeekNumber(d: Date) {
    const date = new Date(d)
    date.setHours(0, 0, 0, 0)
    date.setDate(date.getDate() + 3 - ((date.getDay() + 6) % 7))
    const week1 = new Date(date.getFullYear(), 0, 4)
    return 1 + Math.round(((date.getTime() - week1.getTime()) / 86400000 - 3 + ((week1.getDay() + 6) % 7)) / 7)
  }

  function getDatesOfWeek(week: number, year: number) {
    const simple = new Date(year, 0, 1 + (week - 1) * 7)
    const dow = simple.getDay()
    const monday = new Date(simple)
    monday.setDate(simple.getDate() - ((dow + 6) % 7))
    const days: Date[] = []
    for (let i = 0; i < 5; i++) {
      const day = new Date(monday)
      day.setDate(monday.getDate() + i)
      days.push(day)
    }
    return days
  }

  const formatDateTime = (startIso: string, endIso: string) => {
  const start = new Date(startIso)
  const end = new Date(endIso)

  const date = start.toLocaleDateString('nl-NL', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric'
  })

  const startTime = start.toLocaleTimeString('nl-NL', {
    hour: '2-digit',
    minute: '2-digit'
  })

  const endTime = end.toLocaleTimeString('nl-NL', {
    hour: '2-digit',
    minute: '2-digit'
  })

  return `${date}, ${startTime} - ${endTime}`
}

  onMounted(() => loadAppointment())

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
    submitUpdate,
    patientName,
    specialistName,
    formatDateTime
  }
}
