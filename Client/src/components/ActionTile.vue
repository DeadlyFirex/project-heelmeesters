<template>
  <button
    @click="handleClick"
    class="
      border border-red-300 rounded-lg p-8 bg-white
      w-full text-left cursor-pointer

      transition-all duration-300 ease-in-out

      hover:bg-red-100
      hover:border-red-600
      hover:shadow-lg
      hover:-translate-y-0.5
    "
  >
    <span class="font-semibold text-3xl mb-1 text-gray-800 group-hover:text-white">{{ title }}</span>
    <p class="mt-2 text-gray-500 group-hover:text-red-100">{{ description }}</p>
  </button>
</template>

<script setup lang="ts">
// Definieer de eigenschappen (Props) die dit component nodig heeft
const props = defineProps<{
  title: string;
  description: string;
  routeName: string; // De naam van de route waarnaar genavigeerd moet worden
}>();

// Definieer de 'events' die dit component kan versturen naar de parent
const emit = defineEmits(['clickAction']);

// Functie die de actie naar de parent stuurt
const handleClick = () => {
  // Verzend de routeName terug naar de parent (SpecialistDashboard)
  emit('clickAction', props.routeName);
};
</script>

<style scoped>
/* Deze sectie is leeg gelaten omdat de stijlen nu in Tailwind staan. */
</style>
const props = defineProps<{
  title: string;
  description: string;
  routeName: string;
}>();

const emit = defineEmits(['clickAction']);
const handleClick = () => {
  emit('clickAction', props.routeName);
};
</script>
