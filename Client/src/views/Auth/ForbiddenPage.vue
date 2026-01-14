<script setup lang="ts">
  import router from '@/router'

  const user = JSON.parse(localStorage.getItem("user") ?? "[]")

  function redirectByRole(roles: string[]) {
    if (roles.includes('SPEC') || roles.includes('Specialist')) {
      router.push('/specialist/dashboard')
    } else if (roles.includes('GP')) {
      router.push('/generalpractitioner/dashboard')
    } else if (roles.includes('PAT')) {
      router.push('/patient/dashboard')
    } else if (roles.includes('ADM')) {
      router.push('/admin/audittrails')
    } else {
      router.push('/dashboard')
    }
  }
</script>

<template>
  <div class="min-h-screen flex flex-col items-center justify-center bg-linear-to-b from-red-100 via-white to-red-50 px-4 py-12">
    <!-- Logo -->
    <img src="/logoheelmeesters.png" alt="De Zachte Heelmeesters" class="h-32 mb-12" />

    <!-- Titel -->
    <h1 id="403" class="text-5xl font-extrabold text-red-900 mb-8 text-center drop-shadow-md">
      403 - Forbidden
    </h1>

    <!-- Korte tekst -->
    <p class="text-center text-gray-700 mb-12 max-w-lg">
      Uw heeft geen toegang tot de pagina die u probeerde te bezoeken.
    </p>

    <!-- Knoppen in card -->
    <div class="flex flex-col md:flex-row gap-6 bg-white p-10 rounded-xl shadow-xl mb-12">
      <button
        type="button"
        @click="redirectByRole(user.roles)"
        class="px-8 py-4 bg-red-900 text-white font-semibold rounded-lg shadow-lg hover:bg-red-800 transform hover:-translate-y-1 transition"
      >
       Terug naar dashboard
      </button>
    </div>

    <!-- Footer -->
    <p class="text-gray-500 text-sm">
      &copy; 2025 De Zachte Heelmeesters. Alle rechten voorbehouden.
    </p>
  </div>
</template>
