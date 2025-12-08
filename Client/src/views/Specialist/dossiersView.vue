<template>
  <div class="view-container">
    <h2>Dossiers Weergave</h2>
    <p>Hier komt de lijst met cliëntendossiers (o.a. van Freddy).</p>
    <router-link to="/specialist/dashboard">Terug naar Dashboard</router-link>
  </div>
</template>

<script>
export default { name: 'DossiersView' }
</script>
<style scoped>
.view-container { padding: 40px; text-align: center; border: 1px dashed #2c3e50; margin: 20px; }
</style>
