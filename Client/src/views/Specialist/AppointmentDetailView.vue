<template>
  <div class="appointment-detail-container">
    <div class="header">
      <h1>Afspraak Details</h1>
    </div>

    <div v-if="loading" class="loading">
      <p>Afspraak laden...</p>
    </div>

    <div v-else-if="!appointment" class="error">
      <p>Afspraak niet gevonden.</p>
    </div>

    <div v-else class="appointment-content">
      <div class="appointment-details">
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
            <span class="value">{{ formatDate(appointment.startTime) }}</span>
          </div>
          <div class="detail-row">
            <span class="label">Starttijd:</span>
            <span class="value">{{ formatTime(appointment.startTime) }}</span>
          </div>
          <div class="detail-row">
            <span class="label">Eindtijd:</span>
            <span class="value">{{ formatTime(appointment.endTime) }}</span>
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
          :disabled="isSubmitting"
        >
          {{ isSubmitting ? 'Bezig met afronden...' : 'Afronden' }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import appointmentService from '../../services/appointmentService'
import type { Appointment } from '../../types/appointment'

const route = useRoute()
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

const completeAppointment = async () => {
  resultError.value = ''
  successMessage.value = ''
  isSubmitting.value = true

  try {
    if (!appointment.value) {
      throw new Error('Afspraak niet geladen')
    }

    await appointmentService.completeAppointment(appointment.value.id, {
      result: completeForm.value.result || undefined
    })

    successMessage.value = 'Afspraak succesvol afgerond!'
    completeForm.value.result = ''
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

.header {
  display: flex;
  align-items: center;
  gap: 20px;
  margin-bottom: 30px;
  border-bottom: 2px solid #42b983;
  padding-bottom: 20px;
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

