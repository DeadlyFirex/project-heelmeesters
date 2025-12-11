<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">

    <HeaderBar title="Add Referral" />

    <main class="flex-grow flex justify-center items-center p-4">

      <div class="w-full max-w-4xl bg-white rounded-3xl shadow-xl flex flex-col md:flex-row justify-center overflow-hidden mx-auto">

        <div class="w-full md:w-1/2 p-8 md:p-12 mx-auto">
          <h3 class="text-2xl font-bold text-black mb-6">Gegevens invullen</h3>

          <div v-if="generalError" class="mb-4 p-3 bg-red-100 text-red-700 rounded text-sm border border-red-200">
            {{ generalError }}
          </div>

          <form @submit.prevent="submitForm" class="space-y-5">

            <ReferralForm
              id="patient"
              label="Patiënt"
              v-model="form.patientId"
              :options="patientOptions"
              :error="fieldErrors.PatientId"
            />

            <ReferralForm
              id="employee"
              label="Specialist / Medewerker"
              v-model="form.employeeId"
              :options="employeeOptions"
              :error="fieldErrors.EmployeeId"
            />

            <div class="flex flex-col text-left">
              <label class="text-sm font-medium text-black mb-1">Reden / Omschrijving</label>
              <textarea
                v-model="form.description"
                rows="4"
                class="border border-gray-300 rounded-lg p-2.5 text-black focus:outline-none focus:ring-2 focus:ring-red-900 focus:border-transparent transition-shadow"
                :class="{ 'border-red-500': fieldErrors.Description }"
                placeholder="Beschrijf de klacht of reden van verwijzing..."
              ></textarea>
              <p v-if="fieldErrors.Description" class="text-red-600 text-xs mt-1">{{ fieldErrors.Description }}</p>
            </div>

            <div class="pt-2">
              <button
                type="submit"
                class="w-full py-3 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors shadow-sm"
              >
                Verstuur Verwijzing
              </button>

              <button
                type="button"
                @click="router.back()"
                class="w-full py-3 mt-2 text-gray-500 hover:text-black text-sm font-semibold transition-colors"
              >
                Annuleren
              </button>
            </div>

          </form>
        </div>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
// Importeer de component die we net gemaakt hebben
import ReferralForm from "@/components/ReferralForm.vue";
import HeaderBar from "@/components/HeaderBar.vue";

// Types voor de dropdown opties
interface OptionItem { id: number; name: string }

const router = useRouter()
const generalError = ref('')
const fieldErrors = ref<Record<string, string>>({})

// Lijsten voor de dropdowns
const patientOptions = ref<OptionItem[]>([])
const employeeOptions = ref<OptionItem[]>([])

// Het formulier model
const form = reactive({
  patientId: '',
  employeeId: '',
  description: ''
})

// 1. Bij het laden van de pagina: Haal data op
onMounted(async () => {
  try {
    // A. Haal Patiënten op
    const resPat = await fetch('http://localhost:55050/api/patient')
    if (resPat.ok) {
      const pats = await resPat.json()
      patientOptions.value = pats.map((p: any) => ({
        id: p.id,
        name: `${p.firstName} ${p.lastName}`
      }))
    }

    // B. Haal Employees op
    const resEmp = await fetch('http://localhost:55050/api/employee')
    if (resEmp.ok) {
      const emps = await resEmp.json()
      employeeOptions.value = emps.map((e: any) => ({
        id: e.id,
        name: `${e.firstName} ${e.lastName}`
      }))
    }

  } catch (e) {
    console.error(e)
    generalError.value = "Kon de lijsten met patiënten of specialisten niet laden. Controleer of de server draait."
  }
})

async function submitForm() {
  generalError.value = ''
  fieldErrors.value = {}

  // 1. Haal de opgeslagen gebruiker (en de token) op
  const storedUserString = localStorage.getItem('user')
  const token = storedUserString ? JSON.parse(storedUserString).token : null

  try {
    const response = await fetch('http://localhost:55050/api/referral', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        // 2. VOEG DEZE REGEL TOE: Stuur de token mee!
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify({
        patientId: Number(form.patientId),
        employeeId: Number(form.employeeId),
        description: form.description
      })
    })

    // ... rest van je code blijft hetzelfde ...
    if (response.ok) {
      alert("Succes! De verwijzing is aangemaakt.")
      form.description = ''
      form.patientId = ''
      form.employeeId = ''
    } else if (response.status === 401) {
      // Als de server alsnog 401 geeft, is de token verlopen
      router.push('/login')
    } else {
      const data = await response.json()
      if (data.errors) {
        if (data.errors.Description) fieldErrors.value.Description = data.errors.Description[0]
        if (data.errors.PatientId) fieldErrors.value.PatientId = data.errors.PatientId[0]
        if (data.errors.EmployeeId) fieldErrors.value.EmployeeId = data.errors.EmployeeId[0]
      } else {
        generalError.value = "Er is iets misgegaan bij het opslaan."
      }
    }
  } catch (e) {
    generalError.value = "Kan geen verbinding maken met de server."
  }
}
</script>
