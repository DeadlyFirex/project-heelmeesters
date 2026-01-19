import { ref } from 'vue'
import http from '@/services/http'

export function useFileUpload() {
  const selectedFile = ref<File | null>(null)
  const uploading = ref(false)
  const success = ref(false)
  const error = ref<string | null>(null)

  function handleFileUpload(event: Event) {
    const target = event.target as HTMLInputElement
    const file = target.files?.[0]
    if (file) {
      if (file.type !== 'application/json' && !file.name.endsWith('.json')) {
        selectedFile.value = null
        error.value = 'Only .json files are allowed'
        success.value = false
        return
      }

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
    console.log(selectedFile)
    try {
      const formData = new FormData()
      formData.append('file', selectedFile.value)

      const response = await http.post('/admin/seed/import', formData, {
        headers: {
          'Content-Type': 'multipart/form-data'
        }
      })

      success.value = true
      console.log('Upload response:', response.data)
    } catch (err: any) {
      console.error(err)
      error.value = err.response?.data?.message || 'Something has gone wrong during the upload.'
    } finally {
      uploading.value = false
    }
  }

  return { selectedFile, handleFileUpload, submitFile, uploading, success, error }
}
