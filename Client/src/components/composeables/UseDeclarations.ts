import http from '@/services/http'
import type { Declaration }  from '@/types/Declaration'
import type { DeclarationLine } from '@/types/DeclarationLine'
import type { Treatment } from '@/types/Treatment'
import { ref, onMounted } from 'vue'

export function useDeclaration() {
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

    declarations.value.forEach(d => { loadDeclarationLines(d.id) })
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
    await http.post(`/declaration/${id}/submit`)
    await loadDeclarations()
  } catch (err: any) {
    console.error(err)
  }
}

onMounted(async () => {
  await loadTreatments()
  await loadDeclarations()
})

return {
  declarations,
  declarationLines,
  treatments,
  isLoading,
  error,
  submitDeclaration,
  formatDate,
  formatDateTime
}
}
