<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">

    <!-- Header -->
    <Header title="Administratie">
    </Header>

    <!-- Content -->
    <div class="declarations-page">

      <ButtonNavigation type="button"
                        @click="router.push('/administrative/dashboard')">
        Ga terug
      </ButtonNavigation>

      <h1>Declaraties</h1>

      <p v-if="isLoading">Declaraties worden geladen…</p>
      <p v-if="error" class="error">{{ error }}</p>

      <table v-if="!isLoading && !error && declarations.length"
             class="declarations-table">
        <thead>
          <tr>
            <th>#</th>
            <th>Patiënt</th>
            <th>Geboortedatum</th>
            <th>Email</th>
            <th>Afspraak</th>
            <th>Specialist</th>
            <th>Verzekeraar</th>
            <th>Aangemaakt op</th>
            <th>Ingediend op</th>
            <th>Acties</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="d in declarations" :key="d.id">
            <td>{{ d.id }}</td>

            <td>{{ d.patientFirstName }} {{ d.patientLastName }}</td>
            <td>{{ formatDate(d.patientDateOfBirth) }}</td>
            <td>{{ d.patientEmail }}</td>

            <td>
              <div>{{ formatDateTime(d.appointmentStartTime) }}</div>
              <div v-if="declarationLines[d.id]?.length"
                   class="remark">
                <div v-for="line in declarationLines[d.id]"
                     :key="line.id">
                  Behandeling: {{ treatments[line.treatmentId]?.description ?? '-' }}
                </div>
              </div>
            </td>

            <td>{{ d.specialistName }}</td>

            <td>
              <div>{{ d.insurerName }}</div>
              <div class="insurer-contact">
                <div>{{ d.insurerPhoneNumber }}</div>
                <div>{{ d.insurerEmail }}</div>
              </div>
            </td>

            <td>{{ formatDateTime(d.createdAt) }}</td>
            <td>
              <span :class="[
                      'status-badge',
                      d.submittedAt ? 'status-submitted' : 'status-pending'
                    ]">
                {{ d.submittedAt ? 'Ingediend' : 'Nog niet ingediend' }}
              </span>

            </td>

            <ButtonNavigation v-if="!d.submittedAt"
                    @click="submitDeclaration(d.id)">
              Versturen
            </ButtonNavigation>

          </tr>
        </tbody>
      </table>

      <p v-if="!isLoading && !error && !declarations.length">
        Er zijn nog geen declaraties gevonden.
      </p>

    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, computed, onMounted } from 'vue'
  import { useRouter } from 'vue-router'
  import Header from '@/components/Header.vue'
  import http from '@/services/http'


  const router = useRouter();

  interface Declaration {
    id: number;

    // Patient
    patientId: number;
    patientFirstName: string;
    patientLastName: string;
    patientEmail: string;
    patientGender: number;
    patientDateOfBirth: string;

    // Appointment
    appointmentId: number;
    appointmentStartTime: string;
    appointmentEndTime: string;
    appointmentRemark: string | null;

    // Specialist
    specialistId: number;
    specialistName: string;

    // Insurer
    insurerId: number;
    insurerName: string;
    insurerPhoneNumber: string;
    insurerEmail: string;

    // Declaration
    createdAt: string;
    submittedAt: string | null;
  }

  interface DeclarationLine {
    id: number
    declarationId: number
    treatmentId: number
    description: string
  }

  interface Treatment {
    id: number
    description: string
  }

  const declarations = ref<Declaration[]>([]);
  const declarationLines = ref<Record<number, DeclarationLine[]>>({})
  const treatments = ref<Record<number, Treatment>>({})
  const isLoading = ref(false);
  const error = ref<string | null>(null);

  const loadDeclarations = async () => {
    isLoading.value = true
    error.value = null

    const loadDeclarationLines = async (declarationId: number) => {
      try {
        const response = await http.get<DeclarationLine[]>(
          `/declaration/${declarationId}/lines`
        )
        declarationLines.value[declarationId] = response.data
      } catch (err) {
        console.error('Fout bij ophalen declarationLines', err)
        declarationLines.value[declarationId] = []
      }
    }

    try {
      const response = await http.get<Declaration[]>('/declaration/all')
      declarations.value = response.data

      declarations.value.forEach(d => {
        loadDeclarationLines(d.id)
      })
    } catch (err: any) {
      console.error(err)
      error.value =
        err?.response?.data?.message ??
        'Er ging iets mis bij het ophalen van de declaraties.'
    } finally {
      isLoading.value = false
    }
  }

  const loadTreatments = async () => {
    const response = await http.get<Treatment[]>('/treatment/all')

    treatments.value = Object.fromEntries(
      response.data.map(t => [t.id, t])
    )
  }

  const formatDateTime = (value: string | null) => {
    if (!value) return '-';
    const date = new Date(value);
    return date.toLocaleString('nl-NL', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const formatDate = (value: string | null) => {
    if (!value) return '-';
    const date = new Date(value);
    return date.toLocaleDateString('nl-NL', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    });
  };

  const submitDeclaration = async (id: number) => {
    try {
      //Polisnummer iets verzinnen

      //Treatment code 

      //cost

      const dto = {
        PolicyNumber: //polisnummer,
        TreatmentCode: //code,
        Cost: //cost
      }

      //const res = await axios.post(`Downstream URL/insurer/declaration/submit`, dto, {headers})
      await http.post(`/declaration/${id}/submit`)
      await loadDeclarations()
    } catch (err: any) {
      if (err.response?.status === 400) {
        console.warn('Declaratie was al ingediend')
        await loadDeclarations()
      }
    }
  }

  onMounted(async () => {
    await loadTreatments()
    await loadDeclarations()
  })
</script>

<style scoped>
  .declarations-page {
    padding: 1.5rem;
  }

  /* Card-look */
  .declarations-table {
    width: 100%;
    border-collapse: collapse;
    background: #ffffff;
    border-radius: 0.5rem;
    overflow: hidden;
    box-shadow: 0 1px 3px rgba(0,0,0,0.08);
  }

  /* Header */
  .declarations-table thead th {
    background-color: #f9fafb;
    font-weight: 600;
    font-size: 0.85rem;
    text-transform: uppercase;
    letter-spacing: 0.03em;
    color: #374151;
    padding: 0.75rem;
    border-bottom: 1px solid #e5e7eb;
  }

  /* Body */
  .declarations-table td {
    padding: 0.75rem;
    font-size: 0.9rem;
    vertical-align: top;
    border-bottom: 1px solid #e5e7eb;
    text-align: center;
  }

  .declarations-table tbody tr:hover {
    background-color: #f9fafb;
  }

  .remark,
  .insurer-contact {
    font-size: 0.8rem;
    color: #6b7280;
    margin-top: 0.25rem;
  }

  /* Status badge */
  .status-badge {
    display: inline-block;
    padding: 0.25rem 0.6rem;
    border-radius: 999px;
    font-size: 0.75rem;
    font-weight: 600;
    white-space: nowrap;
  }

  .status-submitted {
    background-color: #dcfce7;
    color: #166534;
  }

  .status-pending {
    background-color: #fee2e2;
    color: #991b1b;
  }

  /* Error */
  .error {
    color: #b91c1c;
    font-weight: 500;
  }

  ButtonNavigation {
    float: inline-end;
    margin: 20px 20px 0 20px;
  }
</style>
