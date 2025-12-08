<template>
  <div class="specialist-dashboard">
    <h1>Specialisten Dashboard</h1>

    <div class="action-buttons">
      <button @click="goTo('Agenda')" class="btn-action">
        Agenda
      </button>

      <button @click="goTo('Dossiers')" class="btn-action">
        Dossiers
      </button>

      <button @click="goTo('Behandelingen')" class="btn-action">
        Behandelingen
      </button>
    </div>
  </div>
</template>

<script>
import { useRouter } from 'vue-router';

export default {
  name: 'SpecialistDashboard',
  setup() {
    const router = useRouter();

    const goTo = (route) => {
      router.push({ name: route });
    };

    return {
      goTo
    };
  }
}
</script>

<style scoped>
.specialist-dashboard {
  padding: 40px;
  text-align: center;
}

.action-buttons {
  display: flex;
  justify-content: center;
  gap: 20px;
  margin-top: 30px;
}

.btn-action {
  padding: 20px 30px;
  font-size: 1.1em;
  font-weight: bold;
  cursor: pointer;
  border: none;
  border-radius: 8px;
  background-color: #2c3e50; /* Donkerdere kleur voor contrast */
  color: white;
  transition: background-color 0.3s;
}

.btn-action:hover {
  background-color: #34495e;
}
</style>
