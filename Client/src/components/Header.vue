<script setup lang="ts">
import ButtonLogOut from './Buttons/ButtonLogOut.vue'
import ButtonNavigation from './Buttons/ButtonNavigation.vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

const userRaw = localStorage.getItem('user')
const user = userRaw ? JSON.parse(userRaw) : null

// Normalise roles
const normalizedRoles: string[] =
  user?.roles?.map((r: any) =>
    typeof r === 'string' ? r.toUpperCase() : r.code.toUpperCase()
  ) ?? []

interface NavLink {
  label: string
  path: string
  roles: string[]
}

// All navigation paths
const navLinks: NavLink[] = [
  // Patient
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

  // Adminstrative
  { label: 'Declaraties', path: '/administrative/declarations', roles: ['ADT'] },
]

const visibleLinks = navLinks.filter(link =>
  link.roles.some(role => normalizedRoles.includes(role))
)

const isActive = (path: string): boolean => {
  return route.path === path || route.path.startsWith(path + '/')
}
</script>

<template>
  <header class="bg-red-700 text-white p-4 border-b-4 border-red-800" role="banner" aria-label="Hoofdnavigatie">
    <div class="flex items-center justify-between w-full">
      <div class="flex items-center gap-6">
        <img
          src="/logoheelmeesters.png"
          class="h-16 w-auto object-contain"
          alt="Heelmeesters logo"
        />

        <h1 class="text-2xl font-bold bg-linear-to-r from-white to-red-100 bg-clip-text text-transparent">
            {{ title }}
        </h1>
      </div>
<header class="bg-red-700 text-white p-4 border-b-4 border-red-800 relative">
  <div class="flex items-center justify-between w-full">
    <div class="flex items-center gap-4 min-w-0">
      <img
        src="@/assets/logoheelmeesters.png"
        class="h-16 w-auto object-contain"
        alt="Heelmeesters logo"
      />
      <span
        class="text-sm font-semibold max-w-[220px] truncate min-w-fit"
        :title="user.email"
      >
        {{ user.email }}
      </span>
    </div>

      <nav class="inline-flex items-center gap-4 px-4 py-2 w-fit" aria-label="Navigatie menu">
        <!-- Dashboard -->
        <ButtonNavigation v-if="roles && (roles.includes('PAT') || roles.includes('SPEC') || roles.includes('GP'))"
          type="button"
          @click="redirectByRole(user.roles)" aria-label="Ga naar mijn dashboard">
            Dashboard
        </ButtonNavigation>

        <!-- Agenda -->
        <ButtonNavigation v-if="roles && (roles.includes('PAT') || roles.includes('SPEC'))"
          type="button"
          @click="$router.push('/agenda')" aria-label="Ga naar mijn agenda">
            Mijn agenda
        </ButtonNavigation>

        <!-- Patiënts -->
        <ButtonNavigation v-if="roles && roles.includes('PAT')"
          type="button"
          @click="$router.push('/appointments/create')" aria-label="Ga naar da afspraakaanmaak pagina">
            Afspraak maken
        </ButtonNavigation>

        <!-- General practitioners -->
        <ButtonNavigation v-if="roles && roles.includes('GP')"
          type="button"
          @click="$router.push('/generalpractitioner/referral')" aria-label="Ga naar de doorverwijzingaanmaak pagina">
            Doorverwijzingen
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('GP')"
          type="button"
          @click="$router.push('/generalpractitioner/patients')" aria-label="Ga naar de patiëntenoverzicht pagina">
            Patiënten
        </ButtonNavigation>

        <!-- Specialists -->
        <ButtonNavigation v-if="roles && roles.includes('SPEC')"
          type="button"
          @click="$router.push('/specialist/dossiers')" aria-label="Ga naar de patiënten dossiers">
            Dossiërs
        </ButtonNavigation>

        <ButtonNavigation v-if="roles && roles.includes('SPEC')"
          type="button"
          @click="$router.push('/specialist/treatments')" aria-label="Ga naar de behandelingen">
            Behandelingen
        </ButtonNavigation>
      </nav>
    <nav
      class="absolute left-2/5 top-2/5 -translate-x-1/3 -translate-y-1/3 flex flex-wrap justify-center gap-2 px-4 py-2 max-w-[60%]"
      style="max-width: calc(100% - 300px);"
    >
      <ButtonNavigation
        v-for="link in visibleLinks"
        :key="link.path"
        type="button"
        class="px-4 py-2 rounded-md !w-auto"
        :class="[
          isActive(link.path)
            ? 'bg-red-500 text-white font-bold'
            : 'bg-white text-gray-800 hover:bg-red-800 hover:text-white'
        ]"
        :aria-current="isActive(link.path) ? 'page' : undefined"
        @click="router.push(link.path)"
      >
        {{ link.label }}
      </ButtonNavigation>
    </nav>

    <div class="flex justify-end min-w-0">
      <ButtonLogOut>Log uit</ButtonLogOut>
    </div>
  </div>
</header>

</template>
