<template>
    <Header
      title="Administrator"
      :roles="currentUser.roles.map(r => roleById[r]?.Code ?? r.toString())"
    />
  <div class="flex justify-center py-10">
    <div class="p-6 max-w-md w-full bg-white shadow rounded-lg">
      <h2 class="text-lg font-semibold mb-4 text-center">Upload een bestand</h2>

      <label
        tabindex="0"
        class="block w-full text-center px-4 py-6 border-2 border-dashed
              border-gray-300 rounded cursor-pointer
              hover:border-blue-400 hover:bg-blue-50
              focus:outline-none focus:ring-2 focus:ring-blue-400
              transition"
        @click="triggerFileUpload"
        @keydown.enter.prevent="triggerFileUpload"
        @keydown.space.prevent="triggerFileUpload"
      >
        Kies een bestand
        <input
          ref="fileUploadRef"
          id="fileUpload"
          type="file"
          class="hidden"
          @change="handleFileUpload"
        />
      </label>

      <p v-if="selectedFile" class="mt-3 text-gray-700 text-sm text-center">
        Geselecteerd bestand: <span class="font-medium">{{ selectedFile.name }}</span>
      </p>

      <button
        class="mt-4 w-full bg-blue-500 hover:bg-blue-600 text-white font-semibold py-2 px-4 rounded transition"
        :disabled="!selectedFile || uploading"
        @click="submitFile"
      >
        Uploaden
      </button>

      <p v-if="uploading" class="mt-2 text-blue-500 text-center">Uploaden...</p>
      <p v-if="success" class="mt-2 text-green-500 text-center">Upload succesvol!</p>
      <p v-if="error" class="mt-2 text-red-500 text-center">{{ error }}</p>
    </div>
  </div>
</template>
<script setup lang="ts">
import type { User } from '@/types/user'
import type { Role } from '@/types/role'
import { ref } from 'vue'
import Header from '@/components/Header.vue'
import { useFileUpload } from '@/components/composeables/UseFileUpload'

// Rollen
const roles: Role[] = [
  { Id: 1, Name: "Patient", Description: "", Code: "PAT" },
  { Id: 2, Name: "Huisarts", Description: "", Code: "GP" },
  { Id: 3, Name: "Specialist", Description: "", Code: "SPEC" },
  { Id: 4, Name: "Administration", Description: "", Code: "ADT" },
  { Id: 5, Name: "Admin", Description: "", Code: "ADM" }
]
const roleById: Record<number, Role> = {}
roles.forEach(r => (roleById[r.Id] = r))

// Current user
const currentUser = ref<User>(
  JSON.parse(localStorage.getItem('user') ?? '{}')
)

// File upload composable
const { selectedFile, handleFileUpload, submitFile, uploading, success, error } = useFileUpload()

// ✅ TYPED file input ref
const fileUploadRef = ref<HTMLInputElement | null>(null)

// ✅ Trigger file picker (mouse + keyboard)
const triggerFileUpload = () => {
  fileUploadRef.value?.click()
}
</script>
