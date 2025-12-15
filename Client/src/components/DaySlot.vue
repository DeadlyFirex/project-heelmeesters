<script setup lang="ts">
import TimeSlot from '@/components/TimeSlot.vue';
import { computed } from 'vue';

const props = defineProps<{
    date: Date
    schedule: { start: Date, end: Date }[]
    duration: number | null
}>()

const emit = defineEmits<{
  (e: 'select', slot: { start: Date, end: Date, date: Date }): void
}>()

const formattedDay = computed(() => {
    return props.date.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric' })
})

function isOverlapping(slotStart: Date, slotEnd: Date) {
    return props.schedule.some(ev => {
        const evStart = new Date(ev.start)
        const evEnd = new Date(ev.end)
        return slotStart < evEnd && slotEnd > evStart
    })
}

const slots = computed(() => {
    if (!props.duration) return []
    const result: { start: Date, end: Date }[] = []
    const dayStart = new Date(props.date)
    dayStart.setHours(8,0,0,0)
    const dayEnd = new Date(props.date)
    dayEnd.setHours(20,0,0,0)

    let current = new Date(dayStart)
    while (current < dayEnd) {
        const slotStart = new Date(current)
        const slotEnd = new Date(current)
        slotEnd.setMinutes(slotEnd.getMinutes() + props.duration)

        if (!isOverlapping(slotStart, slotEnd)) {
            result.push({ start: slotStart, end: slotEnd })
        }

        current.setMinutes(current.getMinutes() + props.duration)
    }

    return result
})

function handleSlotSelect(slot: { start: Date, end: Date }) {
    emit('select', { ...slot, date: props.date })
    console.log({ ...slot, date: props.date })
}
</script>

<template>
    <div class="flex flex-col items-center mb-6">
        <div class="bg-red-700 text-white font-semibold rounded-lg px-4 py-3 text-center shadow-sm w-full max-w-xs">
            <span class="block text-lg">{{ formattedDay.split(' ')[0] }}</span>
            <span class="block text-sm">{{ formattedDay.split(' ')[1] }}</span>
        </div>

        <div class="w-full flex flex-col gap-2 pt-6">
            <TimeSlot 
                v-for="slot in slots" 
                :key="slot.start.toISOString()" 
                :startTime="slot.start" 
                :endTime="slot.end"
                :duration="duration"
                @select="handleSlotSelect"
            />
        </div>
    </div>
</template>