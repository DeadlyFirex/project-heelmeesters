<template>
  <Header title="Afspraak afronden" :showNavigation="false" :showLogout="false" />

  <div class="appointment-detail-container">
    <div class="back-row">
      <button class="btn-back" @click="goBack">← Terug</button>
    </div>

    <div v-if="loading" class="loading">
      <p>Afspraak laden...</p>
    </div>

    <div v-else-if="!appointment" class="error">
      <p>Afspraak niet gevonden.</p>
    </div>

    <div v-else class="appointment-content">
      <div class="appointment-details" :class="{ completed: isCompleted }">
        <div class="status-row">
          <span class="status-label">Afgerond:</span>
          <span :class="['status-badge', isCompleted ? 'badge-completed' : 'badge-pending']">
            {{ isCompleted ? 'Ja' : 'Nee' }}
          </span>
        </div>

        <div class="detail-section">
          <h2>Patiënt Informatie</h2>

          <div class="detail-row">
            <span class="label">Patiënt ID:</span>
            <span class="value">{{ appointment.patientId }}</span>
          </div>
        </div>

        <div class="detail-section">
          <h2>Afspraak Informatie</h2>
          <div class="detail-row">
            <span class="label">Behandeling:</span>
            <span class="value">{{ appointment.referral?.treatment?.description }}</span>
          </div>
          <div class="detail-row">
            <span class="label">Datum:</span>
            <span class="value">{{ formatDate(typeof appointment.startTime === 'string' ? appointment.startTime : appointment.startTime.toISOString()) }}</span>
          </div>
          <div class="detail-row">
            <span class="label">Starttijd:</span>
            <span class="value">{{ formatTime(typeof appointment.startTime === 'string' ? appointment.startTime : appointment.startTime.toISOString()) }}</span>
          </div>
          <div class="detail-row">
            <span class="label">Eindtijd:</span>
            <span class="value">{{ formatTime(typeof appointment.endTime === 'string' ? appointment.endTime : appointment.endTime.toISOString()) }}</span>
          </div>
          <div v-if="appointment.remark" class="detail-row">
            <span class="label">Opmerking:</span>
            <span class="value">{{ appointment.remark }}</span>
          </div>
        </div>

        <div class="detail-section">
          <h2>Afspraakafronddetails</h2>

          <div class="form-group">
            <label for="result">Resultaat/Notities:</label>
            <textarea
              id="result"
              v-model="completeForm.result"
              class="form-input"
              placeholder="Voer hier uw notities in over de afspraak..."
              rows="6"
              :disabled="isCompleted"
              :style="isCompleted ? 'background-color: #f3f4f6; color: #888; cursor: not-allowed;' : ''"
            ></textarea>
          </div>

          <div v-if="resultError" class="error-message">
            {{ resultError }}
          </div>

          <div v-if="successMessage" class="success-message">
            {{ successMessage }}
          </div>
        </div>
      </div>

      <div class="actions">
        <button
          class="btn-complete"
          @click="completeAppointment"
          :disabled="isSubmitting || isCompleted || !completeForm.result.trim()"
          :style="isCompleted ? 'background-color: #d1d5db; color: #666; cursor: not-allowed;' : ''"
        >
          {{ isCompleted ? 'Afgerond' : (isSubmitting ? 'Bezig met afronden...' : 'Afronden') }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import Header from '@/components/Header.vue'
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import appointmentService from '../../services/appointmentService'
import declarationService from '../../services/declarationService'
import type { Appointment } from '../../types/appointment'

const route = useRoute()
const router = useRouter()
const appointmentId = Number(route.params.appointmentId)

const appointment = ref<Appointment | null>(null)
const loading = ref(true)
const isSubmitting = ref(false)
const resultError = ref('')
const successMessage = ref('')

const completeForm = ref({
  result: ''
})

onMounted(async () => {
  try {
    console.log(`Loading appointment with ID: ${appointmentId}`)
    appointment.value = await appointmentService.getAppointmentById(appointmentId)
    completeForm.value.result = appointment.value?.result ?? ''
    console.log('Appointment loaded:', appointment.value)
  } catch (error: any) {
    console.error('Fout bij ophalen afspraak:', error)
    console.error('Error response:', error.response?.data)
    console.error('Error status:', error.response?.status)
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
    successMessage.value = 'Afspraak succesvol afgerond!'

    // Create declaration
    // Declaration payload met vaste Insurer ID = 1. Dit moet later nog aangepast worden maar moet eerst wachten op het stuk vna bavli.
    const declarationPayload = {
      patientId: appointment.value.patientId,
      appointmentId: appointment.value.id,
      specialistId: appointment.value.specialistId,
      insurerId: 1,
      lines: [
        {
          treatmentId: appointment.value.referral?.treatment?.id ?? 1, // Fallback naar 1 als geen treatment
          description: trimmedResult // Gebruik de notitie als beschrijving
        }
      ]
    }
    try {
      await declarationService.createDeclaration(declarationPayload)
      successMessage.value += ' Declaratie aangemaakt.'
    } catch (err: any) {
      resultError.value = 'Declaratie kon niet worden aangemaakt. Fout: ' + (err.response?.data?.error || err.message)
      console.error('Declaratie error:', err)
    }
  } catch (error: any) {
    console.error('Fout bij afronden afspraak:', error)
    resultError.value = error.response?.data?.error || 'Er is een fout opgetreden bij het afronden van de afspraak.'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<style scoped>
.appointment-detail-container {
  max-width: 900px;
  margin: 0 auto;
  padding: 20px;
}

.back-row {
  display: flex;
  justify-content: flex-start;
  margin-bottom: 12px;
}

.btn-back {
  padding: 8px 14px;
  background-color: #f0f0f0;
  color: #333;
  border: 1px solid #ddd;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 600;
  transition: background-color 0.2s, transform 0.1s;
}

.btn-back:hover {
  background-color: #e6e6e6;
}

.btn-back:active {
  transform: translateY(1px);
}

.header h1 {
  margin: 0;
  color: #333;
  font-size: 2em;
  flex: 1;
}

.loading,
.error {
  text-align: center;
  padding: 40px;
  color: #666;
  font-size: 1.1em;
}

.appointment-content {
  display: grid;
  gap: 30px;
}

.appointment-details {
  background: white;
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 30px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.appointment-details.completed {
  border-color: #4ade80;
  box-shadow: 0 4px 10px rgba(74, 222, 128, 0.25);
}

.status-row {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 16px;
}

.status-label {
  font-weight: 700;
  color: #333;
}

.status-badge {
  padding: 6px 12px;
  border-radius: 999px;
  font-weight: 700;
  font-size: 0.95em;
  border: 1px solid transparent;
}

.badge-completed {
  background-color: #dcfce7;
  color: #166534;
  border-color: #4ade80;
}

.badge-pending {
  background-color: #f3f4f6;
  color: #374151;
  border-color: #d1d5db;
}

.detail-section {
  margin-bottom: 25px;
}

.detail-section:last-child {
  margin-bottom: 0;
}

.detail-section h2 {
  margin: 0 0 15px 0;
  color: #333;
  font-size: 1.3em;
  border-bottom: 2px solid #42b983;
  padding-bottom: 10px;
}

.detail-row {
  display: flex;
  justify-content: space-between;
  padding: 10px 0;
  border-bottom: 1px solid #eee;
}

.detail-row:last-child {
  border-bottom: none;
}

.label {
  font-weight: 600;
  color: #555;
  min-width: 150px;
}

.value {
  color: #333;
  text-align: right;
  flex: 1;
}

.form-group {
  margin-top: 15px;
}

.form-group label {
  display: block;
  margin-bottom: 8px;
  font-weight: 600;
  color: #333;
}

.form-input {
  width: 100%;
  padding: 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-family: Arial, sans-serif;
  font-size: 1em;
  resize: vertical;
  box-sizing: border-box;
}

.form-input:focus {
  outline: none;
  border-color: #42b983;
  box-shadow: 0 0 0 3px rgba(66, 185, 131, 0.1);
}

.error-message {
  color: #d32f2f;
  background-color: #ffebee;
  padding: 12px;
  border-radius: 4px;
  margin-top: 15px;
  border-left: 4px solid #d32f2f;
}

.success-message {
  color: #2e7d32;
  background-color: #e8f5e9;
  padding: 12px;
  border-radius: 4px;
  margin-top: 15px;
  border-left: 4px solid #2e7d32;
}

.actions {
  display: flex;
  gap: 15px;
  justify-content: flex-end;
  padding: 20px;
  background-color: #f9f9f9;
  border-radius: 8px;
}

.btn-complete {
  padding: 12px 24px;
  background-color: #42b983;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 1em;
  font-weight: 600;
  transition: all 0.3s;
}

.btn-complete:hover:not(:disabled) {
  background-color: #369970;
  transform: translateY(-2px);
  box-shadow: 0 4px 8px rgba(66, 185, 131, 0.3);
}

.btn-complete:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>
