<script setup lang="ts">
    const props = defineProps<{
    title: string
    condition: any
    message: string | undefined
    error: string
  }>()
</script>

<template>
    <div>
        <p class="font-black text-xl">{{title}}</p>

        <p v-if="condition" class="text-m">
            {{message}}
        </p>

        <p v-else class="text-m">{{error}}</p>
    </div>
</template>