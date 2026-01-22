import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import appointmentService from '../../services/appointmentService'
import type { Appointment } from '../../types/appointment'

export function useAppointmentDetail(){
    const route = useRoute()
    const router = useRouter()
    const appointmentId = Number(route.params.appointmentId)

    let appointment = ref<Appointment | null>(null)
    const loading = ref(true)
    const isSubmitting = ref(false)
    const resultError = ref('')
    const successMessage = ref('')

    const completeForm = ref({
    result: ''
    })

    onMounted(async () => {
    try {
        const user = JSON.parse(localStorage.getItem("user") ?? "[]")

        const selectedAppointment = await appointmentService.getAppointmentById(appointmentId)
        if(selectedAppointment.specialistId !== user.id){
        throw "User unauthorized to view this appointment"
        }
        appointment.value = selectedAppointment

        completeForm.value.result = appointment.value?.result ?? ''
    } catch (error: any) {
        console.error('Fout bij het ophalen van de afspraak:', error.response?.data)
    } finally {
        loading.value = false
    }
    })

    const formatDate = (dateString: string): string => {
    const date = new Date(dateString)
    return date.toLocaleDateString('nl-NL', {
        weekday: 'long',
        year: 'numeric',
        month: 'long',
        day: 'numeric'
    })
    }

    const formatTime = (dateString: string): string => {
    const date = new Date(dateString)
    return date.toLocaleTimeString('nl-NL', {
        hour: '2-digit',
        minute: '2-digit'
    })
    }

    const goBack = () => {
    router.back()
    }

    const isCompleted = computed(() => !!appointment.value?.result?.trim())

    const completeAppointment = async () => {
    if (isCompleted.value) return;
    resultError.value = ''
    successMessage.value = ''
    isSubmitting.value = true

    try {
        const trimmedResult = completeForm.value.result.trim()

        if (!trimmedResult) {
        resultError.value = 'Notitie is verplicht om af te ronden.'
        return
        }

        if (!appointment.value) {
        throw new Error('Afspraak niet geladen')
        }

        await appointmentService.completeAppointment(appointment.value.id, {
        result: trimmedResult
        })

        appointment.value.result = trimmedResult
        completeForm.value.result = trimmedResult
        successMessage.value = 'Afspraak succesvol afgerond en declaratie aangemaakt.'

    } catch (error: any) {
        console.error('Fout bij afronden afspraak:', error)
        resultError.value = error.response?.data?.error || 'Er is een fout opgetreden bij het afronden van de afspraak.'
    } finally {
        isSubmitting.value = false
    }
    
    }

    return {
    appointment,
    loading,
    isSubmitting,
    isCompleted,
    completeForm,
    resultError,
    successMessage,
    formatDate,
    formatTime,
    goBack,
    completeAppointment
  }
}
