<script setup lang="ts">
import ButtonLogOut from './Buttons/ButtonLogOut.vue';
import ButtonNavigation from './Buttons/ButtonNavigation.vue';
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

// Haal gebruiker uit localStorage
const userRaw = localStorage.getItem('user')
const user = userRaw ? JSON.parse(userRaw) : null

const normalizedRoles = user?.roles?.map((r: any) => typeof r === 'string' ? r.toUpperCase() : r.code.toUpperCase()) || []
console.log(user)
interface NavLink {
  label: string
  path: string
  roles: string[]
}

const navLinks: NavLink[] = [
  { label: 'Dashboard', path: '/patient/dashboard', roles: ['PAT'] },
  { label: 'Mijn agenda', path: '/agenda', roles: ['PAT', 'SPEC'] },
  { label: 'Afspraak maken', path: '/appointments/create', roles: ['PAT'] },

  // Specialist
  { label: 'Specialist Dashboard', path: '/specialist/dashboard', roles: ['SPEC'] },
  { label: 'Dossiers', path: '/specialist/dossiers', roles: ['SPEC'] },
  { label: 'Behandelingen', path: '/specialist/treatments', roles: ['SPEC'] },

  // General Practitioner
  { label: 'GP Dashboard', path: '/generalpractitioner/dashboard', roles: ['GP'] },
  { label: 'Verwijzingen', path: '/generalpractitioner/referral', roles: ['GP'] },
  { label: 'Patienten', path: '/generalpractitioner/patients', roles: ['GP'] },

  // Admin
  { label: 'AuditTrails inzien', path: '/admin/audittrails', roles: ['ADM'] },
  { label: 'Rollen Beheren', path: '/admin/manageroles', roles: ['ADM'] },
  { label: 'Personeel Beheren', path: '/admin/employeemanage', roles: ['ADM'] },
  { label: 'Personeelslijst Importeren', path: '/admin/massimport', roles: ['ADM'] },
  { label: 'Patienten Anonimiseren', path: '/admin/anonymize', roles: ['ADM'] },
]

const visibleLinks = navLinks.filter(link =>
  link.roles.some((r: string) => normalizedRoles.includes(r)) &&
  route.path !== link.path
)
</script>


<template>
  <header class="bg-red-700 text-white p-4 border-b-4 border-red-800">
    <div class="flex items-center justify-between w-full">
      <div class="flex items-center gap-6">
        <img
          src="@/assets/logoheelmeesters.png"
          class="h-16 w-auto object-contain"
          alt="Heelmeesters logo"
        />
      </div>

      <nav class="inline-flex items-center gap-4 px-4 py-2 w-fit">
        <ButtonNavigation
          v-for="link in visibleLinks"
          :key="link.path"
          type="button"
          @click="router.push(link.path)"
        >
          {{ link.label }}
        </ButtonNavigation>
      </nav>

      <ButtonLogOut>Log uit</ButtonLogOut>
    </div>
  </header>
</template>
