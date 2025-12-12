<template>
  <!-- v-bind="attrs" forwardt alle niet-reactieve attrs (zoals id, aria, @click enz.)
       :class merge't onze logout-classes met eventuele extra class-props -->
  <Button
    v-bind="attrs"
    class="!w-auto bg-red-600 hover:bg-red-500 px-4 py-1.5 rounded-lg transition-all duration-300 text-white font-semibold shadow-md hover:shadow-lg hover:scale-105 transform"
  >
    Log uit
  </Button>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useAttrs } from 'vue'
import Button from './Button.vue'

// useAttrs pakt overige attrs (zoals @click, id, aria-*, class, etc.)
const attrs = useAttrs()

// extraClass als je die expliciet wil meegeven via prop "class" in parent
// (useAttrs bevat ook class, maar we halen 'm expliciet zodat we makkelijk kunnen overrulen)
const extraClass = computed(() => {
  // attrs.class kan string of undefined; we willen die veilig gebruiken
  const c = (attrs as Record<string, any>).class
  return c ?? ''
})

</script>