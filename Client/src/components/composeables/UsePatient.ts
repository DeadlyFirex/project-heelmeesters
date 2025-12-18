import { ref, onMounted } from 'vue'
import http from '@/services/http'

export type Specialist = {
  id: number
  firstName?: string
  lastName?: string
}

export type Treatment = {
  id: number
  description?: string
}

export type Referral = {
  id: number
  treatment?: Treatment | null
}

export type Appointment = {
  id: number
  patientId?: number
  specialistId?: number
  referralId?: number
  startTime?: string
  endTime?: string
  remark?: string
  result?: string
  specialist?: Specialist | null
  referral?: Referral | null
}

export function usePatient() {
  const appointments = ref<Appointment[]>([])

  const showConfirm = ref(false)
  const isCancelling = ref(false)
  const appointmentToCancel = ref<Appointment | null>(null)
  const showToast = ref(false)
  const toastMessage = ref('')

  const notify = (message: string, timeoutMs = 3000) => {
    toastMessage.value = message
    showToast.value = true
    window.setTimeout(() => { showToast.value = false }, timeoutMs)
  }

  const fetchAppointments = async () => {
    try {
      const response = await http.get<Appointment[]>('/appointment/patient/own')
      appointments.value = response.data ?? []
    } catch (err) {
      console.error('Error fetching appointments:', err)
      appointments.value = []
      notify('Kon afspraken niet ophalen.')
    }
  }

  const openCancelModal = (appointment: Appointment) => {
    appointmentToCancel.value = appointment
    showConfirm.value = true
  }

  const closeCancelModal = () => {
    showConfirm.value = false
    appointmentToCancel.value = null
  }

  const confirmCancel = async () => {
    if (!appointmentToCancel.value?.id) return
    try {
      isCancelling.value = true
      // Use the backend DELETE route: DELETE /appointment/{id}
      await http.del(`/appointment/${appointmentToCancel.value.id}`)
      appointments.value = appointments.value.filter(a => a.id !== appointmentToCancel.value!.id)
      closeCancelModal()
      notify('Afspraak geannuleerd.')
    } catch (err) {
      console.error('Error cancelling appointment:', err)
      notify('Annuleren is mislukt. Probeer het later opnieuw.')
    } finally {
      isCancelling.value = false
    }
  }

  const formatDate = (dateStr?: string) => {
    if (!dateStr) return '-'
    try {
      const d = new Date(dateStr)
      return d.toLocaleDateString('nl-NL')
    } catch {
      return '-'
    }
  }

  const formatTime = (dateStr?: string) => {
    if (!dateStr) return '-'
    try {
      const d = new Date(dateStr)
      return d.toLocaleTimeString('nl-NL', { hour: '2-digit', minute: '2-digit' })
    } catch {
      return '-'
    }
  }

  const formatTimeRange = (appointment: Appointment) => {
    if (!appointment.startTime) return '-'
    const start = appointment.startTime
    const end = appointment.endTime
    const startTime = formatTime(start)
    const endTime = end ? formatTime(end) : '?'
    return `${startTime} - ${endTime}`
  }

  const getSpecialistName = (appointment: Appointment) => {
    if (appointment.specialist) {
      const first = appointment.specialist.firstName || ''
      const last = appointment.specialist.lastName || ''
      return `${first} ${last}`.trim() || '-'
    }
    return '-'
  }

  const getTreatmentDescription = (appointment: Appointment) => {
    return appointment.referral?.treatment?.description || '-'
  }

  onMounted(fetchAppointments)

  return {
    // state
    appointments,
    showConfirm,
    isCancelling,
    appointmentToCancel,
    showToast,
    toastMessage,

    // actions
    fetchAppointments,
    openCancelModal,
    closeCancelModal,
    confirmCancel,
    notify,

    // helpers
    formatDate,
    formatTime,
    formatTimeRange,
    getSpecialistName,
    getTreatmentDescription
  }
}

