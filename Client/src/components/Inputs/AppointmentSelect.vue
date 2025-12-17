<script setup lang="ts">
    import Select from './Select.vue';

    const props = defineProps<{
        id: string
        label: string | null
        data: { id: number, value: string }[]
    }>()

    const emit = defineEmits<{
    (e: 'update:modelValue', val: number | null): void
    }>()

    function onChange(e: Event) {
    const val = (e.target as HTMLSelectElement).value
    emit('update:modelValue', val === '' ? null : Number(val))
    }
</script>

<template>
    <div class="w-full max-w-md flex flex-col gap-4">
        <label :for="id" class="text-gray-700 font-medium">{{label}}</label>
        <Select :id="id" :data="data" @change="onChange" noLabel></Select>

        <slot>
        </slot>
    </div>
</template>