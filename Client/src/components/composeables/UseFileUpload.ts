// /src/composables/useFileUpload.ts
import { ref } from 'vue'

export function useFileUpload() {
  const selectedFile = ref<File | null>(null)

  function handleFileUpload(event: Event) {
    const target = event.target as HTMLInputElement
    const file = target.files?.[0]
    if (file) {
      selectedFile.value = file
    }
  }

  async function submitFile() {
    if (!selectedFile.value) return

    // Hier kan je een echte upload doen:
    // const formData = new FormData()
    // formData.append('file', selectedFile.value)
    // await http.post('/upload', formData)

    alert(`Bestand ${selectedFile.value.name} is klaargezet om te uploaden!`)
  }

  return { selectedFile, handleFileUpload, submitFile }
}
