// /src/composables/useFileUpload.ts
import { ref } from 'vue'
import http from '@/services/http' // jouw axios instance

export function useFileUpload() {
  const selectedFile = ref<File | null>(null)
  const uploading = ref(false)
  const success = ref(false)
  const error = ref<string | null>(null)

  function handleFileUpload(event: Event) {
    const target = event.target as HTMLInputElement
    const file = target.files?.[0]
    if (file) {
      selectedFile.value = file
      success.value = false
      error.value = null
    }
  }

  async function submitFile() {
    if (!selectedFile.value) return

    uploading.value = true
    success.value = false
    error.value = null

    try {
      const formData = new FormData()
      formData.append('file', selectedFile.value)

      // API call naar jouw endpoint
      const response = await http.post('/admin/seed/import', formData, {
        headers: {
          'Content-Type': 'multipart/form-data'
        }
      })

      success.value = true
      console.log('Upload response:', response.data)
    } catch (err: any) {
      console.error(err)
      error.value = err.response?.data?.message || 'Er is iets misgegaan bij upload.'
    } finally {
      uploading.value = false
    }
  }

  return { selectedFile, handleFileUpload, submitFile, uploading, success, error }
}
